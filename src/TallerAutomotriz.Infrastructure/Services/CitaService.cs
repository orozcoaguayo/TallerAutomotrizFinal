using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Gestión de citas. El conflicto de horarios se calcula únicamente sobre el asesor:
/// <c>citas</c> no tiene relación con técnicos ni con <c>horarios_empleado</c>.
/// </summary>
public sealed class CitaService : ICitaService
{
    private const int MaxPageSize = 100;
    private static readonly string[] EstatusActivos = { "programada", "confirmada" };

    private readonly TallerAutomotrizDbContext _context;

    public CitaService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<CitaDto>> ListAsync(
        string? texto, string? estatus, int? idAsesor, DateTime? desde, DateTime? hasta,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Citas
            .AsNoTracking()
            .Include(c => c.IdClienteNavigation)
            .Include(c => c.IdVehiculoNavigation)
            .Include(c => c.IdEmpleadoAsesorNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(c =>
                c.IdClienteNavigation.NombreRazonSocial.ToUpper().Contains(term) ||
                c.IdVehiculoNavigation.Vin.ToUpper().Contains(term) ||
                (c.IdVehiculoNavigation.Placas != null && c.IdVehiculoNavigation.Placas.ToUpper().Contains(term)) ||
                c.MotivoVisita.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus))
        {
            var value = estatus.Trim().ToLowerInvariant();
            query = query.Where(c => c.Estatus == value);
        }

        if (idAsesor.HasValue)
            query = query.Where(c => c.IdEmpleadoAsesor == idAsesor.Value);

        if (desde.HasValue)
            query = query.Where(c => c.FechaHoraProgramada >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(c => c.FechaHoraProgramada <= hasta.Value);

        var total = await query.CountAsync(cancellationToken);
        var citas = await query
            .OrderBy(c => c.FechaHoraProgramada)
            .ThenBy(c => c.IdCita)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<CitaDto>
        {
            Items = citas.Select(MapCita).ToList(),
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<CitaDetalleDto?> GetAsync(int idCita, CancellationToken cancellationToken = default)
    {
        var cita = await _context.Citas
            .AsNoTracking()
            .Include(c => c.IdClienteNavigation)
            .Include(c => c.IdVehiculoNavigation)
            .Include(c => c.IdEmpleadoAsesorNavigation)
            .FirstOrDefaultAsync(c => c.IdCita == idCita, cancellationToken);

        if (cita is null)
            return null;

        var servicios = await _context.CitaServicios
            .AsNoTracking()
            .Where(cs => cs.IdCita == idCita)
            .Join(_context.CatalogoServicios,
                cs => cs.IdServicio,
                s => s.IdServicio,
                (cs, s) => new CitaServicioDto
                {
                    IdCita = cs.IdCita,
                    IdServicio = cs.IdServicio,
                    CodigoServicio = s.CodigoServicio,
                    NombreServicio = s.NombreServicio,
                    PrecioBase = s.PrecioBase,
                    Observaciones = cs.Observaciones
                })
            .OrderBy(s => s.NombreServicio)
            .ToListAsync(cancellationToken);

        var recepcion = await _context.Recepciones
            .AsNoTracking()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdEmpleadoRecepcionaNavigation)
            .Include(r => r.IdVehiculoNavigation)
            .FirstOrDefaultAsync(r => r.IdCita == idCita, cancellationToken);

        return new CitaDetalleDto
        {
            Cita = MapCita(cita),
            Servicios = servicios,
            Recepcion = recepcion is null ? null : MapRecepcion(recepcion)
        };
    }

    public async Task<ServiceResult<CitaDto>> CreateAsync(
        CitaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CitaValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<CitaDto>.Invalid(validation);

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == request.IdCliente, cancellationToken))
            return ServiceResult<CitaDto>.NotFound("Cliente no encontrado.");

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == request.IdVehiculo, cancellationToken))
            return ServiceResult<CitaDto>.NotFound("Vehículo no encontrado.");

        if (request.IdEmpleadoAsesor is > 0 &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAsesor && e.Estatus == "activo", cancellationToken))
            return ServiceResult<CitaDto>.Invalid("El asesor no existe o no está activo.");

        var servicios = await ResolveServiciosAsync(request.IdServicios, cancellationToken);
        if (servicios is null)
            return ServiceResult<CitaDto>.Invalid("Uno o más servicios no existen o no están activos.");

        if (request.IdEmpleadoAsesor is > 0)
        {
            var disponibilidad = await GetDisponibilidadAsync(
                request.IdEmpleadoAsesor.Value, request.FechaHoraProgramada,
                request.DuracionEstimadaMin, null, cancellationToken);
            if (!disponibilidad.Disponible)
                return ServiceResult<CitaDto>.Conflict("El asesor ya tiene una cita en ese horario.");
        }

        var cita = new Cita
        {
            IdCliente = request.IdCliente,
            IdVehiculo = request.IdVehiculo,
            IdEmpleadoAsesor = request.IdEmpleadoAsesor is > 0 ? request.IdEmpleadoAsesor : null,
            FechaHoraProgramada = request.FechaHoraProgramada,
            DuracionEstimadaMin = request.DuracionEstimadaMin,
            Canal = request.Canal.Trim().ToLowerInvariant(),
            MotivoVisita = request.MotivoVisita.Trim(),
            Estatus = "programada",
            FechaCreacion = DateTime.UtcNow
        };

        foreach (var idServicio in servicios)
            cita.CitaServicios.Add(new CitaServicio { IdServicio = idServicio });

        _context.Citas.Add(cita);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CitaDto>.Ok((await GetAsync(cita.IdCita, cancellationToken))!.Cita);
    }

    public async Task<ServiceResult<CitaDto>> UpdateAsync(
        int idCita, CitaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CitaValidator.ValidateSave(request);
        if (!validation.IsValid)
            return ServiceResult<CitaDto>.Invalid(validation);

        var cita = await _context.Citas
            .Include(c => c.CitaServicios)
            .FirstOrDefaultAsync(c => c.IdCita == idCita, cancellationToken);

        if (cita is null)
            return ServiceResult<CitaDto>.NotFound("Cita no encontrada.");

        if (cita.Estatus is "cancelada" or "atendida" or "no_asistio")
            return ServiceResult<CitaDto>.Conflict("La cita ya está cerrada; no puede reprogramarse.");

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == request.IdCliente, cancellationToken))
            return ServiceResult<CitaDto>.NotFound("Cliente no encontrado.");

        if (!await _context.Vehiculos.AnyAsync(v => v.IdVehiculo == request.IdVehiculo, cancellationToken))
            return ServiceResult<CitaDto>.NotFound("Vehículo no encontrado.");

        if (request.IdEmpleadoAsesor is > 0 &&
            !await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAsesor && e.Estatus == "activo", cancellationToken))
            return ServiceResult<CitaDto>.Invalid("El asesor no existe o no está activo.");

        var servicios = await ResolveServiciosAsync(request.IdServicios, cancellationToken);
        if (servicios is null)
            return ServiceResult<CitaDto>.Invalid("Uno o más servicios no existen o no están activos.");

        if (request.IdEmpleadoAsesor is > 0)
        {
            var disponibilidad = await GetDisponibilidadAsync(
                request.IdEmpleadoAsesor.Value, request.FechaHoraProgramada,
                request.DuracionEstimadaMin, idCita, cancellationToken);
            if (!disponibilidad.Disponible)
                return ServiceResult<CitaDto>.Conflict("El asesor ya tiene una cita en ese horario.");
        }

        cita.IdCliente = request.IdCliente;
        cita.IdVehiculo = request.IdVehiculo;
        cita.IdEmpleadoAsesor = request.IdEmpleadoAsesor is > 0 ? request.IdEmpleadoAsesor : null;
        cita.FechaHoraProgramada = request.FechaHoraProgramada;
        cita.DuracionEstimadaMin = request.DuracionEstimadaMin;
        cita.Canal = request.Canal.Trim().ToLowerInvariant();
        cita.MotivoVisita = request.MotivoVisita.Trim();

        var actuales = cita.CitaServicios.Select(cs => cs.IdServicio).ToList();
        foreach (var idServicio in actuales.Except(servicios))
        {
            var quitar = cita.CitaServicios.First(cs => cs.IdServicio == idServicio);
            cita.CitaServicios.Remove(quitar);
        }
        foreach (var idServicio in servicios.Except(actuales))
            cita.CitaServicios.Add(new CitaServicio { IdServicio = idServicio });

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<CitaDto>.Ok((await GetAsync(idCita, cancellationToken))!.Cita);
    }

    public async Task<ServiceResult<CitaDto>> ChangeStatusAsync(
        int idCita, CitaCambioEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CitaValidator.ValidateCambioEstatus(request);
        if (!validation.IsValid)
            return ServiceResult<CitaDto>.Invalid(validation);

        var cita = await _context.Citas.FindAsync(new object[] { idCita }, cancellationToken);
        if (cita is null)
            return ServiceResult<CitaDto>.NotFound("Cita no encontrada.");

        var estatus = request.Estatus.Trim().ToLowerInvariant();
        cita.Estatus = estatus;
        cita.MotivoCancelacion = estatus == "cancelada"
            ? request.MotivoCancelacion!.Trim()
            : null;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<CitaDto>.Ok((await GetAsync(idCita, cancellationToken))!.Cita);
    }

    public async Task<DisponibilidadAsesorDto> GetDisponibilidadAsync(
        int idAsesor, DateTime fechaHoraProgramada, short duracionEstimadaMin,
        int? idCitaExcluir = null, CancellationToken cancellationToken = default)
    {
        var fin = fechaHoraProgramada.AddMinutes(duracionEstimadaMin);
        var query = _context.Citas
            .AsNoTracking()
            .Include(c => c.IdClienteNavigation)
            .Include(c => c.IdVehiculoNavigation)
            .Include(c => c.IdEmpleadoAsesorNavigation)
            .Where(c => c.IdEmpleadoAsesor == idAsesor &&
                        EstatusActivos.Contains(c.Estatus) &&
                        c.FechaHoraProgramada < fin &&
                        fechaHoraProgramada < c.FechaHoraProgramada.AddMinutes(c.DuracionEstimadaMin));

        if (idCitaExcluir.HasValue)
            query = query.Where(c => c.IdCita != idCitaExcluir.Value);

        var conflictos = (await query
            .OrderBy(c => c.FechaHoraProgramada)
            .ToListAsync(cancellationToken))
            .Select(MapCita)
            .ToList();

        return new DisponibilidadAsesorDto
        {
            IdEmpleadoAsesor = idAsesor,
            FechaHoraProgramada = fechaHoraProgramada,
            DuracionEstimadaMin = duracionEstimadaMin,
            Disponible = conflictos.Count == 0,
            Conflictos = conflictos
        };
    }

    public async Task<IReadOnlyList<ServicioCatalogoDto>> GetServiciosAsync(CancellationToken cancellationToken = default)
        => await _context.CatalogoServicios
            .AsNoTracking()
            .Where(s => s.Activo)
            .OrderBy(s => s.NombreServicio)
            .Select(s => new ServicioCatalogoDto
            {
                IdServicio = s.IdServicio,
                CodigoServicio = s.CodigoServicio,
                NombreServicio = s.NombreServicio,
                PrecioBase = s.PrecioBase,
                Activo = s.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<EmpleadoCatalogoDto>> GetAsesoresAsync(CancellationToken cancellationToken = default)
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

    private async Task<List<int>?> ResolveServiciosAsync(
        IReadOnlyList<int>? ids, CancellationToken cancellationToken)
    {
        var servicios = ids?.Where(x => x > 0).Distinct().ToList() ?? new List<int>();
        if (servicios.Count == 0)
            return servicios;

        var activos = await _context.CatalogoServicios
            .AsNoTracking()
            .Where(s => s.Activo && servicios.Contains(s.IdServicio))
            .Select(s => s.IdServicio)
            .ToListAsync(cancellationToken);

        return activos.Count == servicios.Count ? servicios : null;
    }

    private static CitaDto MapCita(Cita cita) => new()
    {
        IdCita = cita.IdCita,
        IdCliente = cita.IdCliente,
        NombreCliente = cita.IdClienteNavigation.NombreRazonSocial,
        IdVehiculo = cita.IdVehiculo,
        Vin = cita.IdVehiculoNavigation.Vin,
        Placas = cita.IdVehiculoNavigation.Placas,
        IdEmpleadoAsesor = cita.IdEmpleadoAsesor,
        NombreAsesor = cita.IdEmpleadoAsesorNavigation is null
            ? null
            : (cita.IdEmpleadoAsesorNavigation.Nombre + " " + cita.IdEmpleadoAsesorNavigation.ApellidoPaterno).Trim(),
        FechaHoraProgramada = cita.FechaHoraProgramada,
        DuracionEstimadaMin = cita.DuracionEstimadaMin,
        FechaHoraFinCalculada = cita.FechaHoraProgramada.AddMinutes(cita.DuracionEstimadaMin),
        Canal = cita.Canal,
        MotivoVisita = cita.MotivoVisita,
        Estatus = cita.Estatus,
        MotivoCancelacion = cita.MotivoCancelacion,
        FechaCreacion = cita.FechaCreacion
    };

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
