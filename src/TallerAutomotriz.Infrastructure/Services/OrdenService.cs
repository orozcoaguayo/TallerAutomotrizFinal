using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Órdenes de trabajo: apertura 1:1 desde recepción, historial de estado,
/// asignación de técnicos y liberación. Sin totales ni CFDI.
/// </summary>
public sealed class OrdenService : IOrdenService
{
    private const int MaxPageSize = 100;
    private static readonly string[] RolesTecnico = { "tecnico_lider", "tecnico_apoyo" };

    private readonly TallerAutomotrizDbContext _context;

    public OrdenService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<OrdenTrabajoDto>> ListAsync(
        string? texto, int? idEstadoOrden, string? prioridad,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.OrdenesTrabajos
            .AsNoTracking()
            .Include(o => o.IdRecepcionNavigation.IdClienteNavigation)
            .Include(o => o.IdRecepcionNavigation.IdVehiculoNavigation)
            .Include(o => o.IdEstadoOrdenNavigation)
            .Include(o => o.IdEmpleadoAsesorNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(o =>
                o.FolioOrden.ToUpper().Contains(term) ||
                o.IdRecepcionNavigation.FolioRecepcion.ToUpper().Contains(term) ||
                o.IdRecepcionNavigation.IdClienteNavigation.NombreRazonSocial.ToUpper().Contains(term) ||
                o.IdRecepcionNavigation.IdVehiculoNavigation.Vin.ToUpper().Contains(term));
        }

        if (idEstadoOrden.HasValue)
            query = query.Where(o => o.IdEstadoOrden == idEstadoOrden.Value);

        if (!string.IsNullOrWhiteSpace(prioridad))
        {
            var value = prioridad.Trim().ToLowerInvariant();
            query = query.Where(o => o.Prioridad == value);
        }

        var total = await query.CountAsync(cancellationToken);
        var ordenes = await query
            .OrderByDescending(o => o.FechaApertura)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<OrdenTrabajoDto>
        {
            Items = ordenes.Select(MapOrden).ToList(),
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<OrdenDetalleDto?> GetAsync(int idOrdenTrabajo, CancellationToken cancellationToken = default)
    {
        var orden = await _context.OrdenesTrabajos
            .AsNoTracking()
            .Include(o => o.IdRecepcionNavigation.IdClienteNavigation)
            .Include(o => o.IdRecepcionNavigation.IdVehiculoNavigation)
            .Include(o => o.IdRecepcionNavigation.IdEmpleadoRecepcionaNavigation)
            .Include(o => o.IdEstadoOrdenNavigation)
            .Include(o => o.IdEmpleadoAsesorNavigation)
            .FirstOrDefaultAsync(o => o.IdOrdenTrabajo == idOrdenTrabajo, cancellationToken);

        if (orden is null)
            return null;

        var recepcion = await _context.Recepciones
            .AsNoTracking()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdEmpleadoRecepcionaNavigation)
            .Include(r => r.IdVehiculoNavigation)
            .FirstAsync(r => r.IdRecepcion == orden.IdRecepcion, cancellationToken);

        var asignaciones = await GetAsignacionesAsync(idOrdenTrabajo, cancellationToken);
        var historial = await GetHistorialAsync(idOrdenTrabajo, cancellationToken);

        return new OrdenDetalleDto
        {
            Orden = MapOrden(orden),
            Recepcion = MapRecepcion(recepcion),
            Asignaciones = asignaciones,
            HistorialEstados = historial
        };
    }

    public async Task<ServiceResult<OrdenTrabajoDto>> CreateFromRecepcionAsync(
        OrdenCreacionRequest request, CancellationToken cancellationToken = default)
    {
        var validation = OrdenValidator.ValidateCreacion(request);
        if (!validation.IsValid)
            return ServiceResult<OrdenTrabajoDto>.Invalid(validation);

        var recepcion = await _context.Recepciones
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRecepcion == request.IdRecepcion, cancellationToken);

        if (recepcion is null)
            return ServiceResult<OrdenTrabajoDto>.NotFound("Recepción no encontrada.");

        if (await _context.OrdenesTrabajos.AnyAsync(o => o.IdRecepcion == request.IdRecepcion, cancellationToken))
            return ServiceResult<OrdenTrabajoDto>.Conflict("La recepción ya tiene una orden de trabajo.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAsesor && e.Estatus == "activo", cancellationToken))
            return ServiceResult<OrdenTrabajoDto>.Invalid("El asesor no existe o no está activo.");

        if (!await _context.Usuarios.AnyAsync(u => u.IdUsuario == request.IdUsuario && u.Activo, cancellationToken))
            return ServiceResult<OrdenTrabajoDto>.Invalid("El usuario del historial no existe o no está activo.");

        var estado = await ResolveEstadoInicialAsync(request.IdEstadoOrdenInicial, cancellationToken);
        if (estado is null)
            return ServiceResult<OrdenTrabajoDto>.Invalid("El estado inicial no existe o es final.");

        var folio = await FolioHelper.GenerarUnicoAsync(
            "OT",
            (value, ct) => _context.OrdenesTrabajos.AnyAsync(o => o.FolioOrden == value, ct),
            cancellationToken);

        var ahora = DateTime.UtcNow;
        var prioridad = string.IsNullOrWhiteSpace(request.Prioridad)
            ? "normal"
            : request.Prioridad.Trim().ToLowerInvariant();

        var orden = new OrdenesTrabajo
        {
            IdRecepcion = request.IdRecepcion,
            IdEstadoOrden = estado.IdEstadoOrden,
            IdEmpleadoAsesor = request.IdEmpleadoAsesor,
            FolioOrden = folio,
            TipoOrden = request.TipoOrden.Trim().ToLowerInvariant(),
            Prioridad = prioridad,
            FechaApertura = ahora,
            FechaPromesaEntrega = request.FechaPromesaEntrega
        };

        orden.HistorialEstadoOrdens.Add(new HistorialEstadoOrden
        {
            IdOrdenTrabajo = orden.IdOrdenTrabajo,
            IdEstadoAnterior = null,
            IdEstadoNuevo = estado.IdEstadoOrden,
            IdUsuario = request.IdUsuario,
            FechaCambio = ahora,
            Comentario = request.Comentario?.Trim()
        });

        _context.OrdenesTrabajos.Add(orden);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<OrdenTrabajoDto>.Ok((await GetAsync(orden.IdOrdenTrabajo, cancellationToken))!.Orden);
    }

    public async Task<ServiceResult<OrdenTrabajoDto>> ChangeStatusAsync(
        int idOrdenTrabajo, OrdenCambioEstadoRequest request, CancellationToken cancellationToken = default)
    {
        var validation = OrdenValidator.ValidateCambioEstado(request);
        if (!validation.IsValid)
            return ServiceResult<OrdenTrabajoDto>.Invalid(validation);

        var orden = await _context.OrdenesTrabajos.FindAsync(new object[] { idOrdenTrabajo }, cancellationToken);
        if (orden is null)
            return ServiceResult<OrdenTrabajoDto>.NotFound("Orden de trabajo no encontrada.");

        var estadoActual = await _context.EstadosOrdens.FindAsync(new object[] { orden.IdEstadoOrden }, cancellationToken);
        if (estadoActual is not null && estadoActual.EsFinal)
            return ServiceResult<OrdenTrabajoDto>.Conflict("La orden ya está en un estado final.");

        var estadoNuevo = await _context.EstadosOrdens.FindAsync(new object[] { request.IdEstadoOrden }, cancellationToken);
        if (estadoNuevo is null)
            return ServiceResult<OrdenTrabajoDto>.NotFound("Estado de orden no encontrado.");

        if (orden.IdEstadoOrden == estadoNuevo.IdEstadoOrden)
            return ServiceResult<OrdenTrabajoDto>.Conflict("La orden ya está en ese estado.");

        if (estadoActual is not null &&
            estadoNuevo.OrdenFlujo < estadoActual.OrdenFlujo &&
            !(estadoNuevo.EsFinal && estadoNuevo.ClaveEstado.Contains("cancel", StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult<OrdenTrabajoDto>.Conflict(
                $"Transición no permitida: no se puede retroceder del estado '{estadoActual.NombreEstado}' a '{estadoNuevo.NombreEstado}'.");
        }

        if (!await _context.Usuarios.AnyAsync(u => u.IdUsuario == request.IdUsuario && u.Activo, cancellationToken))
            return ServiceResult<OrdenTrabajoDto>.Invalid("El usuario del historial no existe o no está activo.");

        var anterior = orden.IdEstadoOrden;
        orden.IdEstadoOrden = estadoNuevo.IdEstadoOrden;
        if (estadoNuevo.EsFinal)
        {
            orden.FechaCierre = DateTime.UtcNow;
            var recepcion = await _context.Recepciones.FindAsync(new object[] { orden.IdRecepcion }, cancellationToken);
            if (recepcion is not null && recepcion.Estatus == "abierta")
                recepcion.Estatus = "cerrada";
        }

        orden.HistorialEstadoOrdens.Add(new HistorialEstadoOrden
        {
            IdOrdenTrabajo = idOrdenTrabajo,
            IdEstadoAnterior = anterior,
            IdEstadoNuevo = estadoNuevo.IdEstadoOrden,
            IdUsuario = request.IdUsuario,
            FechaCambio = DateTime.UtcNow,
            Comentario = request.Comentario?.Trim()
        });

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<OrdenTrabajoDto>.Ok((await GetAsync(idOrdenTrabajo, cancellationToken))!.Orden);
    }

    public async Task<ServiceResult<OrdenTrabajoDto>> UpdateAsync(
        int idOrdenTrabajo, OrdenUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var tipos = new[] { "correctivo", "preventivo", "garantia", "siniestro" };
        var prioridades = new[] { "baja", "normal", "alta", "urgente" };
        var tipo = request.TipoOrden?.Trim().ToLowerInvariant() ?? string.Empty;
        var prioridad = string.IsNullOrWhiteSpace(request.Prioridad) ? "normal" : request.Prioridad.Trim().ToLowerInvariant();

        if (!tipos.Contains(tipo))
            return ServiceResult<OrdenTrabajoDto>.Invalid("TipoOrden debe ser 'correctivo', 'preventivo', 'garantia' o 'siniestro'.");
        if (!prioridades.Contains(prioridad))
            return ServiceResult<OrdenTrabajoDto>.Invalid("Prioridad debe ser 'baja', 'normal', 'alta' o 'urgente'.");

        var orden = await _context.OrdenesTrabajos.FindAsync(new object[] { idOrdenTrabajo }, cancellationToken);
        if (orden is null)
            return ServiceResult<OrdenTrabajoDto>.NotFound("Orden de trabajo no encontrada.");

        var estadoActual = await _context.EstadosOrdens.FindAsync(new object[] { orden.IdEstadoOrden }, cancellationToken);
        if (estadoActual is { EsFinal: true })
            return ServiceResult<OrdenTrabajoDto>.Conflict("No se puede editar una orden en estado final.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoAsesor && e.Estatus == "activo", cancellationToken))
            return ServiceResult<OrdenTrabajoDto>.Invalid("El asesor no existe o no está activo.");

        orden.IdEmpleadoAsesor = request.IdEmpleadoAsesor;
        orden.TipoOrden = tipo;
        orden.Prioridad = prioridad;
        orden.FechaPromesaEntrega = request.FechaPromesaEntrega;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<OrdenTrabajoDto>.Ok((await GetAsync(idOrdenTrabajo, cancellationToken))!.Orden);
    }

    public async Task<ServiceResult<AsignacionOrdenDto>> AssignAsync(
        int idOrdenTrabajo, AsignacionOrdenSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = OrdenValidator.ValidateAsignacion(request);
        if (!validation.IsValid)
            return ServiceResult<AsignacionOrdenDto>.Invalid(validation);

        if (!await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == idOrdenTrabajo, cancellationToken))
            return ServiceResult<AsignacionOrdenDto>.NotFound("Orden de trabajo no encontrada.");

        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleado && e.Estatus == "activo", cancellationToken))
            return ServiceResult<AsignacionOrdenDto>.Invalid("El empleado no existe o no está activo.");

        var rol = request.RolAsignacion.Trim().ToLowerInvariant();
        if (await _context.AsignacionesOrdens.AnyAsync(a =>
                a.IdOrdenTrabajo == idOrdenTrabajo &&
                a.IdEmpleado == request.IdEmpleado &&
                a.RolAsignacion == rol &&
                a.FechaLiberacion == null, cancellationToken))
            return ServiceResult<AsignacionOrdenDto>.Conflict("El empleado ya tiene esa asignación activa en la orden.");

        // Disponibilidad de mecánicos: se valida aquí, aparte del solape de asesor en citas.
        if (RolesTecnico.Contains(rol) &&
            await _context.AsignacionesOrdens.AnyAsync(a =>
                a.IdEmpleado == request.IdEmpleado &&
                a.IdOrdenTrabajo != idOrdenTrabajo &&
                a.FechaLiberacion == null &&
                RolesTecnico.Contains(a.RolAsignacion), cancellationToken))
            return ServiceResult<AsignacionOrdenDto>.Conflict("El técnico tiene otra asignación activa; libérela antes de asignarlo.");

        var asignacion = new AsignacionesOrden
        {
            IdOrdenTrabajo = idOrdenTrabajo,
            IdEmpleado = request.IdEmpleado,
            RolAsignacion = rol,
            FechaAsignacion = DateTime.UtcNow,
            FechaLiberacion = null
        };

        _context.AsignacionesOrdens.Add(asignacion);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<AsignacionOrdenDto>.Ok((await GetAsignacionesAsync(idOrdenTrabajo, cancellationToken))
            .First(a => a.IdAsignacionOrden == asignacion.IdAsignacionOrden));
    }

    public async Task<ServiceResult<AsignacionOrdenDto>> ReleaseAsync(
        int idOrdenTrabajo, int idAsignacionOrden, CancellationToken cancellationToken = default)
    {
        var asignacion = await _context.AsignacionesOrdens
            .FirstOrDefaultAsync(a => a.IdAsignacionOrden == idAsignacionOrden && a.IdOrdenTrabajo == idOrdenTrabajo, cancellationToken);

        if (asignacion is null)
            return ServiceResult<AsignacionOrdenDto>.NotFound("Asignación no encontrada.");

        if (asignacion.FechaLiberacion.HasValue)
            return ServiceResult<AsignacionOrdenDto>.Conflict("La asignación ya fue liberada.");

        asignacion.FechaLiberacion = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<AsignacionOrdenDto>.Ok((await GetAsignacionesAsync(idOrdenTrabajo, cancellationToken))
            .First(a => a.IdAsignacionOrden == idAsignacionOrden));
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetHistorialAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default)
        => await _context.HistorialEstadoOrdens
            .AsNoTracking()
            .Where(h => h.IdOrdenTrabajo == idOrdenTrabajo)
            .OrderBy(h => h.FechaCambio)
            .ThenBy(h => h.IdHistorialEstado)
            .Select(h => new HistorialEstadoOrdenDto
            {
                IdHistorialEstado = h.IdHistorialEstado,
                IdEstadoAnterior = h.IdEstadoAnterior,
                ClaveEstadoAnterior = h.IdEstadoAnteriorNavigation == null ? null : h.IdEstadoAnteriorNavigation.ClaveEstado,
                IdEstadoNuevo = h.IdEstadoNuevo,
                ClaveEstadoNuevo = h.IdEstadoNuevoNavigation.ClaveEstado,
                IdUsuario = h.IdUsuario,
                NombreUsuario = h.IdUsuarioNavigation.NombreUsuario,
                FechaCambio = h.FechaCambio,
                Comentario = h.Comentario
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AsignacionOrdenDto>> GetAsignacionesAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default)
        => await _context.AsignacionesOrdens
            .AsNoTracking()
            .Where(a => a.IdOrdenTrabajo == idOrdenTrabajo)
            .OrderBy(a => a.FechaAsignacion)
            .ThenBy(a => a.IdAsignacionOrden)
            .Select(a => new AsignacionOrdenDto
            {
                IdAsignacionOrden = a.IdAsignacionOrden,
                IdOrdenTrabajo = a.IdOrdenTrabajo,
                IdEmpleado = a.IdEmpleado,
                NombreEmpleado = (a.IdEmpleadoNavigation.Nombre + " " + a.IdEmpleadoNavigation.ApellidoPaterno).Trim(),
                RolAsignacion = a.RolAsignacion,
                FechaAsignacion = a.FechaAsignacion,
                FechaLiberacion = a.FechaLiberacion
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<EstadoOrdenDto>> GetEstadosAsync(CancellationToken cancellationToken = default)
        => await _context.EstadosOrdens
            .AsNoTracking()
            .OrderBy(e => e.OrdenFlujo)
            .Select(e => new EstadoOrdenDto
            {
                IdEstadoOrden = e.IdEstadoOrden,
                ClaveEstado = e.ClaveEstado,
                NombreEstado = e.NombreEstado,
                OrdenFlujo = e.OrdenFlujo,
                EsFinal = e.EsFinal,
                ColorHex = e.ColorHex
            })
            .ToListAsync(cancellationToken);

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

    public async Task<IReadOnlyList<UsuarioRegistroDto>> GetUsuariosAsync(CancellationToken cancellationToken = default)
        => await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Activo)
            .OrderBy(u => u.NombreUsuario)
            .Select(u => new UsuarioRegistroDto
            {
                IdUsuario = u.IdUsuario,
                NombreUsuario = u.NombreUsuario
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RecepcionDto>> GetRecepcionesSinOrdenAsync(CancellationToken cancellationToken = default)
    {
        var idsConOrden = _context.OrdenesTrabajos.Select(o => o.IdRecepcion);
        var recepciones = await _context.Recepciones
            .AsNoTracking()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdEmpleadoRecepcionaNavigation)
            .Include(r => r.IdVehiculoNavigation)
            .Where(r => r.Estatus == "abierta" && !idsConOrden.Contains(r.IdRecepcion))
            .OrderByDescending(r => r.FechaHoraRecepcion)
            .Take(100)
            .ToListAsync(cancellationToken);

        return recepciones.Select(MapRecepcion).ToList();
    }

    private async Task<EstadosOrden?> ResolveEstadoInicialAsync(
        int? idEstadoOrden, CancellationToken cancellationToken)
    {
        if (idEstadoOrden.HasValue)
        {
            var estado = await _context.EstadosOrdens.FindAsync(new object[] { idEstadoOrden.Value }, cancellationToken);
            return estado is { EsFinal: false } ? estado : null;
        }

        return await _context.EstadosOrdens
            .AsNoTracking()
            .OrderBy(e => e.OrdenFlujo)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static OrdenTrabajoDto MapOrden(OrdenesTrabajo o) => new()
    {
        IdOrdenTrabajo = o.IdOrdenTrabajo,
        IdRecepcion = o.IdRecepcion,
        FolioRecepcion = o.IdRecepcionNavigation.FolioRecepcion,
        IdEstadoOrden = o.IdEstadoOrden,
        ClaveEstado = o.IdEstadoOrdenNavigation.ClaveEstado,
        NombreEstado = o.IdEstadoOrdenNavigation.NombreEstado,
        IdEmpleadoAsesor = o.IdEmpleadoAsesor,
        NombreAsesor = (o.IdEmpleadoAsesorNavigation.Nombre + " " + o.IdEmpleadoAsesorNavigation.ApellidoPaterno).Trim(),
        FolioOrden = o.FolioOrden,
        TipoOrden = o.TipoOrden,
        Prioridad = o.Prioridad,
        FechaApertura = o.FechaApertura,
        FechaPromesaEntrega = o.FechaPromesaEntrega,
        FechaCierre = o.FechaCierre,
        NombreCliente = o.IdRecepcionNavigation.IdClienteNavigation.NombreRazonSocial,
        Vin = o.IdRecepcionNavigation.IdVehiculoNavigation.Vin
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
