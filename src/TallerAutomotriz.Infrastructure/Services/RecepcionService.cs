using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Recepciones de vehículos. El folio se genera en la API porque la BD no tiene serie.
/// La conversión desde cita marca la cita como atendida y escribe el kilometraje en la misma operación.
/// </summary>
public sealed class RecepcionService : IRecepcionService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public RecepcionService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<RecepcionDto>> ListAsync(
        string? texto, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Recepciones
            .AsNoTracking()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdEmpleadoRecepcionaNavigation)
            .Include(r => r.IdVehiculoNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(r =>
                r.FolioRecepcion.ToUpper().Contains(term) ||
                r.IdVehiculoNavigation.Vin.ToUpper().Contains(term) ||
                r.IdClienteNavigation.NombreRazonSocial.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus))
        {
            var value = estatus.Trim().ToLowerInvariant();
            query = query.Where(r => r.Estatus == value);
        }

        var total = await query.CountAsync(cancellationToken);
        var recepciones = await query
            .OrderByDescending(r => r.FechaHoraRecepcion)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<RecepcionDto>
        {
            Items = recepciones.Select(MapRecepcion).ToList(),
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<RecepcionDto?> GetAsync(int idRecepcion, CancellationToken cancellationToken = default)
    {
        var recepcion = await _context.Recepciones
            .AsNoTracking()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdEmpleadoRecepcionaNavigation)
            .Include(r => r.IdVehiculoNavigation)
            .FirstOrDefaultAsync(r => r.IdRecepcion == idRecepcion, cancellationToken);

        return recepcion is null ? null : MapRecepcion(recepcion);
    }

    public async Task<ServiceResult<RecepcionDto>> CreateAsync(
        RecepcionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = RecepcionValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<RecepcionDto>.Invalid(validation);

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == request.IdCliente, cancellationToken))
            return ServiceResult<RecepcionDto>.NotFound("Cliente no encontrado.");

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == request.IdVehiculo, cancellationToken))
            return ServiceResult<RecepcionDto>.NotFound("Vehículo no encontrado.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoRecepciona && e.Estatus == "activo", cancellationToken))
            return ServiceResult<RecepcionDto>.Invalid("El empleado que recibe no existe o no está activo.");

        Cita? cita = null;
        if (request.IdCita.HasValue)
        {
            cita = await _context.Citas
                .FirstOrDefaultAsync(c => c.IdCita == request.IdCita.Value, cancellationToken);

            if (cita is null)
                return ServiceResult<RecepcionDto>.NotFound("Cita no encontrada.");

            if (await _context.Recepciones.AnyAsync(r => r.IdCita == cita.IdCita, cancellationToken))
                return ServiceResult<RecepcionDto>.Conflict("La cita ya tiene una recepción asociada.");

            if (cita.IdCliente != request.IdCliente || cita.IdVehiculo != request.IdVehiculo)
                return ServiceResult<RecepcionDto>.Invalid("Cliente y vehículo deben coincidir con la cita.");
        }

        var folio = await FolioHelper.GenerarUnicoAsync(
            "RC",
            (value, ct) => _context.Recepciones.AnyAsync(r => r.FolioRecepcion == value, ct),
            cancellationToken);

        var recepcion = new Recepcione
        {
            IdCita = cita?.IdCita,
            IdVehiculo = request.IdVehiculo,
            IdCliente = request.IdCliente,
            IdEmpleadoRecepciona = request.IdEmpleadoRecepciona,
            FolioRecepcion = folio,
            FechaHoraRecepcion = DateTime.UtcNow,
            NivelCombustible = request.NivelCombustible.Trim().ToLowerInvariant(),
            MotivoIngreso = request.MotivoIngreso.Trim(),
            ObjetosPersonales = request.ObjetosPersonales?.Trim(),
            Estatus = "abierta"
        };

        _context.Recepciones.Add(recepcion);

        if (request.Kilometraje.HasValue)
        {
            _context.HistorialKilometrajes.Add(new HistorialKilometraje
            {
                IdVehiculo = request.IdVehiculo,
                IdRecepcionNavigation = recepcion,
                Kilometraje = request.Kilometraje.Value,
                FechaLectura = request.FechaKilometraje ?? DateTime.UtcNow,
                Fuente = "recepcion"
            });
        }

        if (cita is not null)
            cita.Estatus = "atendida";

        await _context.SaveChangesAsync(cancellationToken);

        var dto = (await GetAsync(recepcion.IdRecepcion, cancellationToken))!;
        dto.KilometrajeRegistrado = request.Kilometraje;
        return ServiceResult<RecepcionDto>.Ok(dto);
    }

    public async Task<ServiceResult<RecepcionDto>> UpdateAsync(
        int idRecepcion, RecepcionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var niveles = new[] { "vacio", "1/4", "1/2", "3/4", "lleno" };
        var nivel = request.NivelCombustible?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!niveles.Contains(nivel))
            return ServiceResult<RecepcionDto>.Invalid("NivelCombustible debe ser 'vacio', '1/4', '1/2', '3/4' o 'lleno'.");
        if (string.IsNullOrWhiteSpace(request.MotivoIngreso) || request.MotivoIngreso.Trim().Length > 500)
            return ServiceResult<RecepcionDto>.Invalid("MotivoIngreso es obligatorio y no debe superar 500 caracteres.");

        var recepcion = await _context.Recepciones.FindAsync(new object[] { idRecepcion }, cancellationToken);
        if (recepcion is null)
            return ServiceResult<RecepcionDto>.NotFound("Recepción no encontrada.");
        if (recepcion.Estatus != "abierta")
            return ServiceResult<RecepcionDto>.Conflict("Solo se pueden editar recepciones abiertas.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoRecepciona && e.Estatus == "activo", cancellationToken))
            return ServiceResult<RecepcionDto>.Invalid("El empleado que recibe no existe o no está activo.");

        recepcion.IdEmpleadoRecepciona = request.IdEmpleadoRecepciona;
        recepcion.NivelCombustible = nivel;
        recepcion.MotivoIngreso = request.MotivoIngreso.Trim();
        recepcion.ObjetosPersonales = request.ObjetosPersonales?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<RecepcionDto>.Ok((await GetAsync(idRecepcion, cancellationToken))!);
    }

    public async Task<ServiceResult<RecepcionDto>> ChangeStatusAsync(
        int idRecepcion, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (nuevo is not ("abierta" or "cerrada" or "cancelada"))
            return ServiceResult<RecepcionDto>.Invalid("Estatus debe ser 'abierta', 'cerrada' o 'cancelada'.");

        var recepcion = await _context.Recepciones.FindAsync(new object[] { idRecepcion }, cancellationToken);
        if (recepcion is null)
            return ServiceResult<RecepcionDto>.NotFound("Recepción no encontrada.");

        if (recepcion.Estatus == nuevo)
            return ServiceResult<RecepcionDto>.Conflict("La recepción ya tiene ese estatus.");

        if (nuevo == "cancelada" && await _context.OrdenesTrabajos.AnyAsync(o => o.IdRecepcion == idRecepcion, cancellationToken))
            return ServiceResult<RecepcionDto>.Conflict("No se puede cancelar una recepción que ya tiene una orden de trabajo.");

        recepcion.Estatus = nuevo;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<RecepcionDto>.Ok((await GetAsync(idRecepcion, cancellationToken))!);
    }

    public async Task<IReadOnlyList<EmpleadoCatalogoDto>> GetEmpleadosAsync(CancellationToken cancellationToken = default)
        => await _context.Empleados
            .AsNoTracking()
            .Where(e => e.Estatus == "activo")
            .OrderBy(e => e.Nombre)
            .Select(e => new EmpleadoCatalogoDto
            {
                IdEmpleado = e.IdEmpleado,
                NombreCompleto = (e.Nombre + " " + e.ApellidoPaterno + " " + (e.ApellidoMaterno ?? "")).Trim(),
                NumeroEmpleado = e.NumeroEmpleado,
                Estatus = e.Estatus
            })
            .ToListAsync(cancellationToken);

    private static RecepcionDto MapRecepcion(Recepcione r) => new()
    {
        IdRecepcion = r.IdRecepcion,
        IdCita = r.IdCita,
        IdVehiculo = r.IdVehiculo,
        Vin = r.IdVehiculoNavigation.Vin,
        IdCliente = r.IdCliente,
        NombreCliente = r.IdClienteNavigation.NombreRazonSocial,
        IdEmpleadoRecepciona = r.IdEmpleadoRecepciona,
        NombreEmpleado = (r.IdEmpleadoRecepcionaNavigation.Nombre + " " + r.IdEmpleadoRecepcionaNavigation.ApellidoPaterno).Trim(),
        FolioRecepcion = r.FolioRecepcion,
        FechaHoraRecepcion = r.FechaHoraRecepcion,
        NivelCombustible = r.NivelCombustible,
        MotivoIngreso = r.MotivoIngreso,
        ObjetosPersonales = r.ObjetosPersonales,
        Estatus = r.Estatus
    };
}
