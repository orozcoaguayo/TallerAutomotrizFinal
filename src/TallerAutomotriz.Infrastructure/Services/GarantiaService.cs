using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

public sealed class GarantiaService : IGarantiaService
{
    private const int MaxPageSize = 100;
    private static readonly string[] TiposGarantia = { "mano_obra", "refaccion", "combinada" };
    private static readonly string[] EstatusGarantia = { "vigente", "reclamada", "vencida", "anulada" };
    private static readonly string[] Dictamenes = { "pendiente", "procede", "no_procede", "parcial" };

    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public GarantiaService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<PagedResult<GarantiaDto>> ListAsync(
        string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Garantias.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(g => g.Estatus == estatus.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(g =>
                g.FolioGarantia.ToUpper().Contains(term) ||
                g.IdOrdenTrabajoNavigation.FolioOrden.ToUpper().Contains(term) ||
                g.Condiciones.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(g => g.IdGarantia)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(g => new GarantiaDto
            {
                IdGarantia = g.IdGarantia,
                IdOrdenTrabajo = g.IdOrdenTrabajo,
                FolioOrden = g.IdOrdenTrabajoNavigation.FolioOrden,
                IdOrdenServicio = g.IdOrdenServicio,
                IdRefaccion = g.IdRefaccion,
                FolioGarantia = g.FolioGarantia,
                TipoGarantia = g.TipoGarantia,
                FechaInicio = g.FechaInicio,
                FechaVencimiento = g.FechaVencimiento,
                KilometrajeLimite = g.KilometrajeLimite,
                Condiciones = g.Condiciones,
                Estatus = g.Estatus
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<GarantiaDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<GarantiaDto?> GetAsync(int idGarantia, CancellationToken cancellationToken = default)
        => await _context.Garantias
            .AsNoTracking()
            .Where(g => g.IdGarantia == idGarantia)
            .Select(g => new GarantiaDto
            {
                IdGarantia = g.IdGarantia,
                IdOrdenTrabajo = g.IdOrdenTrabajo,
                FolioOrden = g.IdOrdenTrabajoNavigation.FolioOrden,
                IdOrdenServicio = g.IdOrdenServicio,
                IdRefaccion = g.IdRefaccion,
                FolioGarantia = g.FolioGarantia,
                TipoGarantia = g.TipoGarantia,
                FechaInicio = g.FechaInicio,
                FechaVencimiento = g.FechaVencimiento,
                KilometrajeLimite = g.KilometrajeLimite,
                Condiciones = g.Condiciones,
                Estatus = g.Estatus,
                Reclamaciones = g.ReclamacionesGarantia.OrderByDescending(r => r.FechaReclamacion).Select(r => new ReclamacionGarantiaDto
                {
                    IdReclamacion = r.IdReclamacion,
                    IdGarantia = r.IdGarantia,
                    IdOrdenTrabajoAtencion = r.IdOrdenTrabajoAtencion,
                    IdEmpleadoDictamina = r.IdEmpleadoDictamina,
                    NombreEmpleadoDictamina = r.IdEmpleadoDictaminaNavigation == null
                        ? null
                        : (r.IdEmpleadoDictaminaNavigation.Nombre + " " + r.IdEmpleadoDictaminaNavigation.ApellidoPaterno).Trim(),
                    DescripcionProblema = r.DescripcionProblema,
                    KilometrajeReclamo = r.KilometrajeReclamo,
                    Dictamen = r.Dictamen,
                    JustificacionDictamen = r.JustificacionDictamen,
                    FechaReclamacion = r.FechaReclamacion,
                    FechaResolucion = r.FechaResolucion
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<GarantiaDto>> CreateAsync(
        GarantiaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoGarantia?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposGarantia.Contains(tipo))
            return ServiceResult<GarantiaDto>.Invalid("TipoGarantia debe ser 'mano_obra', 'refaccion' o 'combinada'.");
        if (request.IdOrdenTrabajo <= 0)
            return ServiceResult<GarantiaDto>.Invalid("IdOrdenTrabajo es obligatorio.");
        if (request.FechaInicio == default || request.FechaVencimiento < request.FechaInicio)
            return ServiceResult<GarantiaDto>.Invalid("FechaVencimiento debe ser igual o posterior a FechaInicio.");
        if (request.KilometrajeLimite is <= 0)
            return ServiceResult<GarantiaDto>.Invalid("KilometrajeLimite debe ser mayor a 0.");
        if (string.IsNullOrWhiteSpace(request.Condiciones) || request.Condiciones.Trim().Length > 500)
            return ServiceResult<GarantiaDto>.Invalid("Condiciones es obligatorio (máx. 500).");

        if (!await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken))
            return ServiceResult<GarantiaDto>.NotFound("Orden de trabajo no encontrada.");

        var folio = await FolioHelper.GenerarUnicoAsync(
            "GAR",
            (v, ct) => _context.Garantias.AnyAsync(g => g.FolioGarantia == v, ct),
            cancellationToken);

        var entity = new Garantia
        {
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdOrdenServicio = request.IdOrdenServicio,
            IdRefaccion = request.IdRefaccion,
            FolioGarantia = folio,
            TipoGarantia = tipo,
            FechaInicio = request.FechaInicio,
            FechaVencimiento = request.FechaVencimiento,
            KilometrajeLimite = request.KilometrajeLimite,
            Condiciones = request.Condiciones.Trim(),
            Estatus = "vigente"
        };

        _context.Garantias.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("garantias", entity.IdGarantia.ToString(), "INSERT", null,
            new { entity.FolioGarantia, entity.IdOrdenTrabajo, entity.TipoGarantia }, cancellationToken: cancellationToken);

        return ServiceResult<GarantiaDto>.Ok((await GetAsync(entity.IdGarantia, cancellationToken))!);
    }

    public async Task<ServiceResult<GarantiaDto>> ChangeStatusAsync(
        int idGarantia, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusGarantia.Contains(nuevo))
            return ServiceResult<GarantiaDto>.Invalid("Estatus debe ser 'vigente', 'reclamada', 'vencida' o 'anulada'.");

        var entity = await _context.Garantias.FindAsync(new object[] { idGarantia }, cancellationToken);
        if (entity is null)
            return ServiceResult<GarantiaDto>.NotFound("Garantía no encontrada.");

        entity.Estatus = nuevo;
        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("garantias", idGarantia.ToString(), "UPDATE", null, new { entity.Estatus }, cancellationToken: cancellationToken);

        return ServiceResult<GarantiaDto>.Ok((await GetAsync(idGarantia, cancellationToken))!);
    }

    public async Task<ServiceResult<ReclamacionGarantiaDto>> AddReclamacionAsync(
        int idGarantia, ReclamacionCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.DescripcionProblema) || request.DescripcionProblema.Trim().Length > 500)
            return ServiceResult<ReclamacionGarantiaDto>.Invalid("DescripcionProblema es obligatoria (máx. 500).");

        var garantia = await _context.Garantias.FindAsync(new object[] { idGarantia }, cancellationToken);
        if (garantia is null)
            return ServiceResult<ReclamacionGarantiaDto>.NotFound("Garantía no encontrada.");
        if (garantia.Estatus is "anulada" or "vencida")
            return ServiceResult<ReclamacionGarantiaDto>.Conflict("No se puede reclamar una garantía anulada o vencida.");

        var entity = new ReclamacionesGarantium
        {
            IdGarantia = idGarantia,
            IdOrdenTrabajoAtencion = request.IdOrdenTrabajoAtencion,
            DescripcionProblema = request.DescripcionProblema.Trim(),
            KilometrajeReclamo = request.KilometrajeReclamo,
            Dictamen = "pendiente",
            FechaReclamacion = DateTime.UtcNow
        };

        garantia.Estatus = "reclamada";
        _context.ReclamacionesGarantia.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<ReclamacionGarantiaDto>.Ok(new ReclamacionGarantiaDto
        {
            IdReclamacion = entity.IdReclamacion,
            IdGarantia = entity.IdGarantia,
            IdOrdenTrabajoAtencion = entity.IdOrdenTrabajoAtencion,
            DescripcionProblema = entity.DescripcionProblema,
            KilometrajeReclamo = entity.KilometrajeReclamo,
            Dictamen = entity.Dictamen,
            FechaReclamacion = entity.FechaReclamacion
        });
    }

    public async Task<ServiceResult<ReclamacionGarantiaDto>> DictaminarReclamacionAsync(
        int idReclamacion, ReclamacionDictamenRequest request, CancellationToken cancellationToken = default)
    {
        var dic = request.Dictamen?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!Dictamenes.Contains(dic) || dic == "pendiente")
            return ServiceResult<ReclamacionGarantiaDto>.Invalid("Dictamen debe ser 'procede', 'no_procede' o 'parcial'.");

        var entity = await _context.ReclamacionesGarantia.FindAsync(new object[] { idReclamacion }, cancellationToken);
        if (entity is null)
            return ServiceResult<ReclamacionGarantiaDto>.NotFound("Reclamación no encontrada.");

        var emp = await _context.Empleados.AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleadoDictamina && e.Estatus == "activo", cancellationToken);
        if (emp is null)
            return ServiceResult<ReclamacionGarantiaDto>.Invalid("Empleado que dictamina no encontrado o inactivo.");

        entity.IdEmpleadoDictamina = request.IdEmpleadoDictamina;
        entity.Dictamen = dic;
        entity.JustificacionDictamen = request.JustificacionDictamen?.Trim();
        entity.FechaResolucion = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<ReclamacionGarantiaDto>.Ok(new ReclamacionGarantiaDto
        {
            IdReclamacion = entity.IdReclamacion,
            IdGarantia = entity.IdGarantia,
            IdOrdenTrabajoAtencion = entity.IdOrdenTrabajoAtencion,
            IdEmpleadoDictamina = entity.IdEmpleadoDictamina,
            NombreEmpleadoDictamina = $"{emp.Nombre} {emp.ApellidoPaterno}".Trim(),
            DescripcionProblema = entity.DescripcionProblema,
            KilometrajeReclamo = entity.KilometrajeReclamo,
            Dictamen = entity.Dictamen,
            JustificacionDictamen = entity.JustificacionDictamen,
            FechaReclamacion = entity.FechaReclamacion,
            FechaResolucion = entity.FechaResolucion
        });
    }
}
