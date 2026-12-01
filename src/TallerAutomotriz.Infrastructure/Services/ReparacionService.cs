using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Módulo de Reparaciones: servicios de orden, operaciones, tareas, asignación de técnicos,
/// registro de tiempos, pruebas de calidad e historial de reparación.
/// </summary>
public sealed class ReparacionService : IReparacionService
{
    private const int MaxPageSize = 100;
    private static readonly string[] EstatusOrdenServicio = { "pendiente", "en_proceso", "terminado", "cancelado" };
    private static readonly string[] EstatusOpTarea = { "pendiente", "en_proceso", "pausada", "terminada" };
    private static readonly string[] RolesTarea = { "responsable", "apoyo" };
    private static readonly string[] TiposTiempo = { "trabajo", "pausa", "espera_refaccion", "espera_autorizacion" };
    private static readonly string[] TiposPrueba = { "ruta", "frenos", "alineacion", "fugas", "electronica", "limpieza" };
    private static readonly string[] ResultadosPrueba = { "aprobada", "reprobada", "condicionada" };

    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public ReparacionService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<PagedResult<OrdenServicioDto>> ListOrdenServiciosAsync(
        string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.OrdenServicios.AsNoTracking().AsQueryable();

        if (idOrdenTrabajo.HasValue)
            query = query.Where(os => os.IdOrdenTrabajo == idOrdenTrabajo.Value);

        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(os => os.Estatus == estatus.Trim().ToLowerInvariant());

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(os =>
                os.IdOrdenTrabajoNavigation.FolioOrden.ToUpper().Contains(term) ||
                os.IdServicioNavigation.NombreServicio.ToUpper().Contains(term) ||
                os.IdServicioNavigation.CodigoServicio.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(os => os.IdOrdenServicio)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(os => new OrdenServicioDto
            {
                IdOrdenServicio = os.IdOrdenServicio,
                IdOrdenTrabajo = os.IdOrdenTrabajo,
                FolioOrden = os.IdOrdenTrabajoNavigation.FolioOrden,
                IdServicio = os.IdServicio,
                CodigoServicio = os.IdServicioNavigation.CodigoServicio,
                NombreServicio = os.IdServicioNavigation.NombreServicio,
                IdDetalleCotizacion = os.IdDetalleCotizacion,
                Cantidad = os.Cantidad,
                PrecioAplicado = os.PrecioAplicado,
                Estatus = os.Estatus,
                FechaInicio = os.FechaInicio,
                FechaFin = os.FechaFin,
                TotalOperaciones = os.OperacionesReparacions.Count
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<OrdenServicioDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<OrdenServicioDetalleDto?> GetOrdenServicioAsync(int idOrdenServicio, CancellationToken cancellationToken = default)
    {
        var os = await _context.OrdenServicios
            .AsNoTracking()
            .Where(x => x.IdOrdenServicio == idOrdenServicio)
            .Select(x => new OrdenServicioDto
            {
                IdOrdenServicio = x.IdOrdenServicio,
                IdOrdenTrabajo = x.IdOrdenTrabajo,
                FolioOrden = x.IdOrdenTrabajoNavigation.FolioOrden,
                IdServicio = x.IdServicio,
                CodigoServicio = x.IdServicioNavigation.CodigoServicio,
                NombreServicio = x.IdServicioNavigation.NombreServicio,
                IdDetalleCotizacion = x.IdDetalleCotizacion,
                Cantidad = x.Cantidad,
                PrecioAplicado = x.PrecioAplicado,
                Estatus = x.Estatus,
                FechaInicio = x.FechaInicio,
                FechaFin = x.FechaFin,
                TotalOperaciones = x.OperacionesReparacions.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (os is null) return null;

        var operaciones = await _context.OperacionesReparacions
            .AsNoTracking()
            .Where(op => op.IdOrdenServicio == idOrdenServicio)
            .OrderBy(op => op.Secuencia)
            .Select(op => new OperacionReparacionDto
            {
                IdOperacion = op.IdOperacion,
                IdOrdenServicio = op.IdOrdenServicio,
                Secuencia = op.Secuencia,
                NombreOperacion = op.NombreOperacion,
                Descripcion = op.Descripcion,
                HorasEstimadas = op.HorasEstimadas,
                Estatus = op.Estatus,
                FechaInicio = op.FechaInicio,
                FechaFin = op.FechaFin,
                Tareas = op.TareasReparacions.OrderBy(t => t.Secuencia).Select(t => new TareaReparacionDto
                {
                    IdTarea = t.IdTarea,
                    IdOperacion = t.IdOperacion,
                    IdFalla = t.IdFalla,
                    Secuencia = t.Secuencia,
                    DescripcionTarea = t.DescripcionTarea,
                    HorasEstimadas = t.HorasEstimadas,
                    RequiereRefaccion = t.RequiereRefaccion,
                    Estatus = t.Estatus,
                    Empleados = t.TareaEmpleados.Select(te => new TareaEmpleadoDto
                    {
                        IdTareaEmpleado = te.IdTareaEmpleado,
                        IdTarea = te.IdTarea,
                        IdEmpleado = te.IdEmpleado,
                        NombreEmpleado = (te.IdEmpleadoNavigation.Nombre + " " + te.IdEmpleadoNavigation.ApellidoPaterno).Trim(),
                        RolEnTarea = te.RolEnTarea,
                        FechaAsignacion = te.FechaAsignacion
                    }).ToList()
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        var pruebas = await ListPruebasCalidadAsync(os.IdOrdenTrabajo, cancellationToken);

        var historial = await _context.HistorialReparacions
            .AsNoTracking()
            .Where(h => h.IdOrdenServicio == idOrdenServicio)
            .OrderByDescending(h => h.FechaEvento)
            .Select(h => new HistorialReparacionDto
            {
                IdHistorialReparacion = h.IdHistorialReparacion,
                IdOrdenServicio = h.IdOrdenServicio,
                IdOperacion = h.IdOperacion,
                IdUsuario = h.IdUsuario,
                NombreUsuario = h.IdUsuarioNavigation.NombreUsuario,
                TipoEvento = h.TipoEvento,
                Descripcion = h.Descripcion,
                FechaEvento = h.FechaEvento
            })
            .ToListAsync(cancellationToken);

        return new OrdenServicioDetalleDto
        {
            Servicio = os,
            Operaciones = operaciones,
            PruebasCalidad = pruebas,
            Historial = historial
        };
    }

    public async Task<ServiceResult<OrdenServicioDto>> CreateOrdenServicioAsync(
        OrdenServicioCreateRequest request, int idUsuario, CancellationToken cancellationToken = default)
    {
        if (request.IdOrdenTrabajo <= 0 || request.IdServicio <= 0)
            return ServiceResult<OrdenServicioDto>.Invalid("IdOrdenTrabajo e IdServicio son obligatorios.");
        if (request.Cantidad <= 0)
            return ServiceResult<OrdenServicioDto>.Invalid("Cantidad debe ser mayor a 0.");
        if (request.PrecioAplicado < 0)
            return ServiceResult<OrdenServicioDto>.Invalid("PrecioAplicado no puede ser negativo.");

        var orden = await _context.OrdenesTrabajos
            .Include(o => o.IdEstadoOrdenNavigation)
            .FirstOrDefaultAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken);
        if (orden is null)
            return ServiceResult<OrdenServicioDto>.NotFound("Orden de trabajo no encontrada.");
        if (orden.IdEstadoOrdenNavigation.EsFinal)
            return ServiceResult<OrdenServicioDto>.Conflict("No se pueden agregar servicios a una orden en estado final.");

        var servicio = await _context.CatalogoServicios
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IdServicio == request.IdServicio && s.Activo, cancellationToken);
        if (servicio is null)
            return ServiceResult<OrdenServicioDto>.NotFound("Servicio no encontrado o inactivo.");

        if (await _context.OrdenServicios.AnyAsync(
                os => os.IdOrdenTrabajo == request.IdOrdenTrabajo && os.IdServicio == request.IdServicio, cancellationToken))
            return ServiceResult<OrdenServicioDto>.Conflict("Ese servicio ya está registrado en la orden de trabajo.");

        var precio = request.PrecioAplicado > 0 ? request.PrecioAplicado : servicio.PrecioBase;
        var entity = new OrdenServicio
        {
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdServicio = request.IdServicio,
            IdDetalleCotizacion = request.IdDetalleCotizacion,
            Cantidad = request.Cantidad,
            PrecioAplicado = precio,
            Estatus = "pendiente"
        };

        _context.OrdenServicios.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        if (idUsuario > 0 && await _context.Usuarios.AnyAsync(u => u.IdUsuario == idUsuario, cancellationToken))
        {
            _context.HistorialReparacions.Add(new HistorialReparacion
            {
                IdOrdenServicio = entity.IdOrdenServicio,
                IdUsuario = idUsuario,
                TipoEvento = "inicio",
                Descripcion = $"Servicio '{servicio.NombreServicio}' agregado a la orden {orden.FolioOrden}.",
                FechaEvento = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(cancellationToken);
        }

        await _audit.LogChangeAsync("orden_servicios", entity.IdOrdenServicio.ToString(), "INSERT", null,
            new { entity.IdOrdenTrabajo, entity.IdServicio, entity.Cantidad, entity.PrecioAplicado }, cancellationToken: cancellationToken);

        return ServiceResult<OrdenServicioDto>.Ok((await GetOrdenServicioAsync(entity.IdOrdenServicio, cancellationToken))!.Servicio);
    }

    public async Task<ServiceResult<OrdenServicioDto>> ChangeOrdenServicioStatusAsync(
        int idOrdenServicio, ReparacionEstatusRequest request, int idUsuario, CancellationToken cancellationToken = default)
    {
        var nuevo = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusOrdenServicio.Contains(nuevo))
            return ServiceResult<OrdenServicioDto>.Invalid("Estatus debe ser 'pendiente', 'en_proceso', 'terminado' o 'cancelado'.");

        var entity = await _context.OrdenServicios.FindAsync(new object[] { idOrdenServicio }, cancellationToken);
        if (entity is null)
            return ServiceResult<OrdenServicioDto>.NotFound("Servicio de orden no encontrado.");

        var anterior = entity.Estatus;
        if (anterior == nuevo)
            return ServiceResult<OrdenServicioDto>.Conflict("El servicio ya tiene ese estatus.");

        var ahora = DateTime.UtcNow;
        entity.Estatus = nuevo;
        if (nuevo == "en_proceso" && !entity.FechaInicio.HasValue)
            entity.FechaInicio = ahora;
        if (nuevo is "terminado" or "cancelado")
            entity.FechaFin = ahora;

        if (idUsuario > 0 && await _context.Usuarios.AnyAsync(u => u.IdUsuario == idUsuario, cancellationToken))
        {
            var tipoEvento = nuevo switch
            {
                "en_proceso" => anterior == "pendiente" ? "inicio" : "reanudacion",
                "terminado" => "finalizacion",
                _ => "cambio_alcance"
            };
            _context.HistorialReparacions.Add(new HistorialReparacion
            {
                IdOrdenServicio = idOrdenServicio,
                IdUsuario = idUsuario,
                TipoEvento = tipoEvento,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion)
                    ? $"Cambio de estatus de '{anterior}' a '{nuevo}'."
                    : request.Descripcion.Trim(),
                FechaEvento = ahora
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("orden_servicios", idOrdenServicio.ToString(), "UPDATE",
            new { Estatus = anterior }, new { Estatus = nuevo }, cancellationToken: cancellationToken);

        return ServiceResult<OrdenServicioDto>.Ok((await GetOrdenServicioAsync(idOrdenServicio, cancellationToken))!.Servicio);
    }

    public async Task<ServiceResult<OperacionReparacionDto>> AddOperacionAsync(
        int idOrdenServicio, OperacionReparacionCreateRequest request, int idUsuario, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.NombreOperacion) || request.NombreOperacion.Trim().Length > 120)
            return ServiceResult<OperacionReparacionDto>.Invalid("NombreOperacion es obligatorio (máx. 120 caracteres).");
        if (request.Secuencia <= 0)
            return ServiceResult<OperacionReparacionDto>.Invalid("Secuencia debe ser mayor a 0.");
        if (request.HorasEstimadas < 0)
            return ServiceResult<OperacionReparacionDto>.Invalid("HorasEstimadas no puede ser negativo.");

        if (!await _context.OrdenServicios.AnyAsync(os => os.IdOrdenServicio == idOrdenServicio, cancellationToken))
            return ServiceResult<OperacionReparacionDto>.NotFound("Servicio de orden no encontrado.");

        if (await _context.OperacionesReparacions.AnyAsync(
                op => op.IdOrdenServicio == idOrdenServicio && op.Secuencia == request.Secuencia, cancellationToken))
            return ServiceResult<OperacionReparacionDto>.Conflict("Ya existe una operación con esa secuencia en este servicio.");

        var op = new OperacionesReparacion
        {
            IdOrdenServicio = idOrdenServicio,
            Secuencia = request.Secuencia,
            NombreOperacion = request.NombreOperacion.Trim(),
            Descripcion = request.Descripcion?.Trim(),
            HorasEstimadas = request.HorasEstimadas,
            Estatus = "pendiente"
        };

        _context.OperacionesReparacions.Add(op);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<OperacionReparacionDto>.Ok(new OperacionReparacionDto
        {
            IdOperacion = op.IdOperacion,
            IdOrdenServicio = op.IdOrdenServicio,
            Secuencia = op.Secuencia,
            NombreOperacion = op.NombreOperacion,
            Descripcion = op.Descripcion,
            HorasEstimadas = op.HorasEstimadas,
            Estatus = op.Estatus,
            FechaInicio = op.FechaInicio,
            FechaFin = op.FechaFin
        });
    }

    public async Task<ServiceResult<OperacionReparacionDto>> ChangeOperacionStatusAsync(
        int idOperacion, ReparacionEstatusRequest request, int idUsuario, CancellationToken cancellationToken = default)
    {
        var nuevo = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusOpTarea.Contains(nuevo))
            return ServiceResult<OperacionReparacionDto>.Invalid("Estatus debe ser 'pendiente', 'en_proceso', 'pausada' o 'terminada'.");

        var op = await _context.OperacionesReparacions.FindAsync(new object[] { idOperacion }, cancellationToken);
        if (op is null)
            return ServiceResult<OperacionReparacionDto>.NotFound("Operación no encontrada.");

        var ahora = DateTime.UtcNow;
        var anterior = op.Estatus;
        op.Estatus = nuevo;
        if (nuevo == "en_proceso" && !op.FechaInicio.HasValue) op.FechaInicio = ahora;
        if (nuevo == "terminada") op.FechaFin = ahora;

        if (idUsuario > 0 && await _context.Usuarios.AnyAsync(u => u.IdUsuario == idUsuario, cancellationToken))
        {
            var tipoEvento = nuevo switch
            {
                "en_proceso" => anterior == "pausada" ? "reanudacion" : "inicio",
                "pausada" => "pausa",
                "terminada" => "finalizacion",
                _ => "cambio_alcance"
            };
            _context.HistorialReparacions.Add(new HistorialReparacion
            {
                IdOrdenServicio = op.IdOrdenServicio,
                IdOperacion = op.IdOperacion,
                IdUsuario = idUsuario,
                TipoEvento = tipoEvento,
                Descripcion = string.IsNullOrWhiteSpace(request.Descripcion)
                    ? $"Operación '{op.NombreOperacion}': {anterior} -> {nuevo}."
                    : request.Descripcion.Trim(),
                FechaEvento = ahora
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<OperacionReparacionDto>.Ok(new OperacionReparacionDto
        {
            IdOperacion = op.IdOperacion,
            IdOrdenServicio = op.IdOrdenServicio,
            Secuencia = op.Secuencia,
            NombreOperacion = op.NombreOperacion,
            Descripcion = op.Descripcion,
            HorasEstimadas = op.HorasEstimadas,
            Estatus = op.Estatus,
            FechaInicio = op.FechaInicio,
            FechaFin = op.FechaFin
        });
    }

    public async Task<ServiceResult<TareaReparacionDto>> AddTareaAsync(
        int idOperacion, TareaReparacionCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.DescripcionTarea) || request.DescripcionTarea.Trim().Length > 250)
            return ServiceResult<TareaReparacionDto>.Invalid("DescripcionTarea es obligatoria (máx. 250 caracteres).");
        if (request.Secuencia <= 0)
            return ServiceResult<TareaReparacionDto>.Invalid("Secuencia debe ser mayor a 0.");
        if (request.HorasEstimadas < 0)
            return ServiceResult<TareaReparacionDto>.Invalid("HorasEstimadas no puede ser negativo.");

        if (!await _context.OperacionesReparacions.AnyAsync(op => op.IdOperacion == idOperacion, cancellationToken))
            return ServiceResult<TareaReparacionDto>.NotFound("Operación no encontrada.");

        if (await _context.TareasReparacions.AnyAsync(
                t => t.IdOperacion == idOperacion && t.Secuencia == request.Secuencia, cancellationToken))
            return ServiceResult<TareaReparacionDto>.Conflict("Ya existe una tarea con esa secuencia en la operación.");

        var tarea = new TareasReparacion
        {
            IdOperacion = idOperacion,
            IdFalla = request.IdFalla,
            Secuencia = request.Secuencia,
            DescripcionTarea = request.DescripcionTarea.Trim(),
            HorasEstimadas = request.HorasEstimadas,
            RequiereRefaccion = request.RequiereRefaccion,
            Estatus = "pendiente"
        };
        _context.TareasReparacions.Add(tarea);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<TareaReparacionDto>.Ok(new TareaReparacionDto
        {
            IdTarea = tarea.IdTarea,
            IdOperacion = tarea.IdOperacion,
            IdFalla = tarea.IdFalla,
            Secuencia = tarea.Secuencia,
            DescripcionTarea = tarea.DescripcionTarea,
            HorasEstimadas = tarea.HorasEstimadas,
            RequiereRefaccion = tarea.RequiereRefaccion,
            Estatus = tarea.Estatus
        });
    }

    public async Task<ServiceResult<TareaReparacionDto>> ChangeTareaStatusAsync(
        int idTarea, ReparacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var nuevo = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusOpTarea.Contains(nuevo))
            return ServiceResult<TareaReparacionDto>.Invalid("Estatus debe ser 'pendiente', 'en_proceso', 'pausada' o 'terminada'.");

        var tarea = await _context.TareasReparacions.FindAsync(new object[] { idTarea }, cancellationToken);
        if (tarea is null)
            return ServiceResult<TareaReparacionDto>.NotFound("Tarea no encontrada.");

        tarea.Estatus = nuevo;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<TareaReparacionDto>.Ok(new TareaReparacionDto
        {
            IdTarea = tarea.IdTarea,
            IdOperacion = tarea.IdOperacion,
            IdFalla = tarea.IdFalla,
            Secuencia = tarea.Secuencia,
            DescripcionTarea = tarea.DescripcionTarea,
            HorasEstimadas = tarea.HorasEstimadas,
            RequiereRefaccion = tarea.RequiereRefaccion,
            Estatus = tarea.Estatus
        });
    }

    public async Task<ServiceResult<TareaEmpleadoDto>> AssignEmpleadoToTareaAsync(
        int idTarea, TareaEmpleadoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var rol = request.RolEnTarea?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!RolesTarea.Contains(rol))
            return ServiceResult<TareaEmpleadoDto>.Invalid("RolEnTarea debe ser 'responsable' o 'apoyo'.");

        if (!await _context.TareasReparacions.AnyAsync(t => t.IdTarea == idTarea, cancellationToken))
            return ServiceResult<TareaEmpleadoDto>.NotFound("Tarea no encontrada.");

        var emp = await _context.Empleados.AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleado && e.Estatus == "activo", cancellationToken);
        if (emp is null)
            return ServiceResult<TareaEmpleadoDto>.Invalid("Empleado no encontrado o inactivo.");

        if (await _context.TareaEmpleados.AnyAsync(
                te => te.IdTarea == idTarea && te.IdEmpleado == request.IdEmpleado, cancellationToken))
            return ServiceResult<TareaEmpleadoDto>.Conflict("El empleado ya está asignado a esa tarea.");

        var asignacion = new TareaEmpleado
        {
            IdTarea = idTarea,
            IdEmpleado = request.IdEmpleado,
            RolEnTarea = rol,
            FechaAsignacion = DateTime.UtcNow
        };
        _context.TareaEmpleados.Add(asignacion);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<TareaEmpleadoDto>.Ok(new TareaEmpleadoDto
        {
            IdTareaEmpleado = asignacion.IdTareaEmpleado,
            IdTarea = asignacion.IdTarea,
            IdEmpleado = asignacion.IdEmpleado,
            NombreEmpleado = $"{emp.Nombre} {emp.ApellidoPaterno}".Trim(),
            RolEnTarea = asignacion.RolEnTarea,
            FechaAsignacion = asignacion.FechaAsignacion
        });
    }

    public async Task<ServiceResult<int>> AddTiempoTrabajoAsync(
        int idTareaEmpleado, TiempoTrabajoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoRegistro?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposTiempo.Contains(tipo))
            return ServiceResult<int>.Invalid("TipoRegistro debe ser 'trabajo', 'pausa', 'espera_refaccion' o 'espera_autorizacion'.");

        if (!await _context.TareaEmpleados.AnyAsync(te => te.IdTareaEmpleado == idTareaEmpleado, cancellationToken))
            return ServiceResult<int>.NotFound("Asignación de tarea no encontrada.");

        var inicio = request.HoraInicio ?? DateTime.UtcNow;
        if (request.HoraFin.HasValue && request.HoraFin.Value < inicio)
            return ServiceResult<int>.Invalid("HoraFin no puede ser anterior a HoraInicio.");

        var entity = new TiemposTrabajo
        {
            IdTareaEmpleado = idTareaEmpleado,
            TipoRegistro = tipo,
            HoraInicio = inicio,
            HoraFin = request.HoraFin,
            Observacion = request.Observacion?.Trim()
        };
        _context.TiemposTrabajos.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<int>.Ok(entity.IdTiempoTrabajo);
    }

    public async Task<IReadOnlyList<PruebaCalidadDto>> ListPruebasCalidadAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default)
        => await _context.PruebasCalidads
            .AsNoTracking()
            .Where(p => p.IdOrdenTrabajo == idOrdenTrabajo)
            .OrderByDescending(p => p.FechaPrueba)
            .Select(p => new PruebaCalidadDto
            {
                IdPruebaCalidad = p.IdPruebaCalidad,
                IdOrdenTrabajo = p.IdOrdenTrabajo,
                IdEmpleadoCalidad = p.IdEmpleadoCalidad,
                NombreEmpleado = (p.IdEmpleadoCalidadNavigation.Nombre + " " + p.IdEmpleadoCalidadNavigation.ApellidoPaterno).Trim(),
                TipoPrueba = p.TipoPrueba,
                KilometrosRecorridos = p.KilometrosRecorridos,
                Resultado = p.Resultado,
                RequiereRetrabajo = p.RequiereRetrabajo,
                Observaciones = p.Observaciones,
                FechaPrueba = p.FechaPrueba
            })
            .ToListAsync(cancellationToken);

    public async Task<ServiceResult<PruebaCalidadDto>> AddPruebaCalidadAsync(
        int idOrdenTrabajo, PruebaCalidadCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoPrueba?.Trim().ToLowerInvariant() ?? string.Empty;
        var res = request.Resultado?.Trim().ToLowerInvariant() ?? string.Empty;

        if (!TiposPrueba.Contains(tipo))
            return ServiceResult<PruebaCalidadDto>.Invalid("TipoPrueba debe ser 'ruta', 'frenos', 'alineacion', 'fugas', 'electronica' o 'limpieza'.");
        if (!ResultadosPrueba.Contains(res))
            return ServiceResult<PruebaCalidadDto>.Invalid("Resultado debe ser 'aprobada', 'reprobada' o 'condicionada'.");
        if (request.KilometrosRecorridos is < 0)
            return ServiceResult<PruebaCalidadDto>.Invalid("KilometrosRecorridos no puede ser negativo.");

        if (!await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == idOrdenTrabajo, cancellationToken))
            return ServiceResult<PruebaCalidadDto>.NotFound("Orden de trabajo no encontrada.");

        var emp = await _context.Empleados.AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleadoCalidad && e.Estatus == "activo", cancellationToken);
        if (emp is null)
            return ServiceResult<PruebaCalidadDto>.Invalid("Empleado de calidad no encontrado o inactivo.");

        var entity = new PruebasCalidad
        {
            IdOrdenTrabajo = idOrdenTrabajo,
            IdEmpleadoCalidad = request.IdEmpleadoCalidad,
            TipoPrueba = tipo,
            KilometrosRecorridos = request.KilometrosRecorridos,
            Resultado = res,
            RequiereRetrabajo = request.RequiereRetrabajo,
            Observaciones = request.Observaciones?.Trim(),
            FechaPrueba = DateTime.UtcNow
        };
        _context.PruebasCalidads.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<PruebaCalidadDto>.Ok(new PruebaCalidadDto
        {
            IdPruebaCalidad = entity.IdPruebaCalidad,
            IdOrdenTrabajo = entity.IdOrdenTrabajo,
            IdEmpleadoCalidad = entity.IdEmpleadoCalidad,
            NombreEmpleado = $"{emp.Nombre} {emp.ApellidoPaterno}".Trim(),
            TipoPrueba = entity.TipoPrueba,
            KilometrosRecorridos = entity.KilometrosRecorridos,
            Resultado = entity.Resultado,
            RequiereRetrabajo = entity.RequiereRetrabajo,
            Observaciones = entity.Observaciones,
            FechaPrueba = entity.FechaPrueba
        });
    }
}
