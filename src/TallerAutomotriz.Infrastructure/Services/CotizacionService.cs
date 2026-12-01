using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Cotizaciones sobre <c>cotizaciones</c>, <c>versiones_cotizacion</c>, <c>detalle_cotizacion</c>
/// y <c>autorizaciones_cotizacion</c>. Los importes se calculan con los impuestos reales
/// de la tabla <c>impuestos</c>; no se crean columnas ni totales en la cabecera.
/// </summary>
public sealed class CotizacionService : ICotizacionService
{
    private const int MaxPageSize = 100;

    private readonly TallerAutomotrizDbContext _context;

    public CotizacionService(TallerAutomotrizDbContext context) => _context = context;

    public async Task<PagedResult<CotizacionResumenDto>> ListAsync(
        int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Cotizaciones
            .AsNoTracking()
            .Include(c => c.IdOrdenTrabajoNavigation)
            .Include(c => c.IdEmpleadoElaboraNavigation)
            .AsQueryable();

        if (idOrdenTrabajo.HasValue)
            query = query.Where(c => c.IdOrdenTrabajo == idOrdenTrabajo.Value);

        if (!string.IsNullOrWhiteSpace(estatus))
        {
            var value = estatus.Trim().ToLowerInvariant();
            query = query.Where(c => c.Estatus == value);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(c => c.FechaCreacion)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new CotizacionResumenDto
            {
                IdCotizacion = c.IdCotizacion,
                IdOrdenTrabajo = c.IdOrdenTrabajo,
                FolioOrden = c.IdOrdenTrabajoNavigation.FolioOrden,
                IdDiagnostico = c.IdDiagnostico,
                IdEmpleadoElabora = c.IdEmpleadoElabora,
                NombreElabora = (c.IdEmpleadoElaboraNavigation.Nombre + " " +
                                 c.IdEmpleadoElaboraNavigation.ApellidoPaterno).Trim(),
                FolioCotizacion = c.FolioCotizacion,
                Estatus = c.Estatus,
                Notas = c.Notas,
                FechaCreacion = c.FechaCreacion,
                UltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (short?)v.NumeroVersion)
                    .FirstOrDefault(),
                TotalUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (decimal?)v.Total)
                    .FirstOrDefault(),
                VigenciaUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (DateOnly?)v.FechaVigencia)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<CotizacionResumenDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<CotizacionDetalleDto?> GetAsync(
        int idCotizacion, CancellationToken cancellationToken = default)
    {
        var resumen = await _context.Cotizaciones
            .AsNoTracking()
            .Include(c => c.IdOrdenTrabajoNavigation)
            .Include(c => c.IdEmpleadoElaboraNavigation)
            .Where(c => c.IdCotizacion == idCotizacion)
            .Select(c => new CotizacionResumenDto
            {
                IdCotizacion = c.IdCotizacion,
                IdOrdenTrabajo = c.IdOrdenTrabajo,
                FolioOrden = c.IdOrdenTrabajoNavigation.FolioOrden,
                IdDiagnostico = c.IdDiagnostico,
                IdEmpleadoElabora = c.IdEmpleadoElabora,
                NombreElabora = (c.IdEmpleadoElaboraNavigation.Nombre + " " +
                                 c.IdEmpleadoElaboraNavigation.ApellidoPaterno).Trim(),
                FolioCotizacion = c.FolioCotizacion,
                Estatus = c.Estatus,
                Notas = c.Notas,
                FechaCreacion = c.FechaCreacion,
                UltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (short?)v.NumeroVersion)
                    .FirstOrDefault(),
                TotalUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (decimal?)v.Total)
                    .FirstOrDefault(),
                VigenciaUltimaVersion = c.VersionesCotizacions
                    .OrderByDescending(v => v.NumeroVersion)
                    .Select(v => (DateOnly?)v.FechaVigencia)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (resumen is null)
            return null;

        var versiones = await _context.VersionesCotizacions
            .AsNoTracking()
            .Where(v => v.IdCotizacion == idCotizacion)
            .OrderByDescending(v => v.NumeroVersion)
            .Select(v => new VersionCotizacionDto
            {
                IdVersionCotizacion = v.IdVersionCotizacion,
                IdCotizacion = v.IdCotizacion,
                NumeroVersion = v.NumeroVersion,
                MotivoVersion = v.MotivoVersion,
                FechaVersion = v.FechaVersion,
                FechaVigencia = v.FechaVigencia,
                Subtotal = v.Subtotal,
                Descuento = v.Descuento,
                ImpuestosTotal = v.ImpuestosTotal,
                Total = v.Total
            })
            .ToListAsync(cancellationToken);

        foreach (var version in versiones)
        {
            version.Detalles = await _context.DetalleCotizacions
                .AsNoTracking()
                .Include(d => d.IdServicioNavigation)
                .Include(d => d.IdRefaccionNavigation)
                .Include(d => d.IdImpuestoNavigation)
                .Where(d => d.IdVersionCotizacion == version.IdVersionCotizacion)
                .OrderBy(d => d.IdDetalleCotizacion)
                .Select(d => new DetalleCotizacionDto
                {
                    IdDetalleCotizacion = d.IdDetalleCotizacion,
                    IdServicio = d.IdServicio,
                    NombreServicio = d.IdServicioNavigation == null
                        ? null : d.IdServicioNavigation.NombreServicio,
                    IdRefaccion = d.IdRefaccion,
                    NombreRefaccion = d.IdRefaccionNavigation == null
                        ? null : d.IdRefaccionNavigation.NombreRefaccion,
                    IdImpuesto = d.IdImpuesto,
                    NombreImpuesto = d.IdImpuestoNavigation.NombreImpuesto,
                    TasaImpuesto = d.IdImpuestoNavigation.Tasa,
                    DescripcionConcepto = d.DescripcionConcepto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    DescuentoPct = d.DescuentoPct,
                    Importe = Math.Round(d.Cantidad * d.PrecioUnitario, 2),
                    ImporteDescuento = Math.Round(
                        d.Cantidad * d.PrecioUnitario * d.DescuentoPct / 100m, 2),
                    ImporteImpuesto = d.IdImpuestoNavigation.TipoFactor == "tasa" &&
                                      d.IdImpuestoNavigation.AplicaA == "traslado"
                        ? Math.Round(
                            d.Cantidad * d.PrecioUnitario * (1 - d.DescuentoPct / 100m) *
                            d.IdImpuestoNavigation.Tasa, 2)
                        : 0m
                })
                .ToListAsync(cancellationToken);

            version.Autorizaciones = await _context.AutorizacionesCotizacions
                .AsNoTracking()
                .Include(a => a.IdAutorizacionClienteNavigation)
                .Where(a => a.IdVersionCotizacion == version.IdVersionCotizacion)
                .OrderByDescending(a => a.FechaDecision)
                .Select(a => new AutorizacionCotizacionDto
                {
                    IdAutorizacionCotizacion = a.IdAutorizacionCotizacion,
                    IdVersionCotizacion = a.IdVersionCotizacion,
                    IdAutorizacionCliente = a.IdAutorizacionCliente,
                    Decision = a.Decision,
                    AlcanceAprobado = a.AlcanceAprobado,
                    NombreQuienAutoriza = a.NombreQuienAutoriza,
                    FechaDecision = a.FechaDecision,
                    Medio = a.IdAutorizacionClienteNavigation.Medio,
                    EstatusAutorizacion = a.IdAutorizacionClienteNavigation.Estatus,
                    Comentario = a.IdAutorizacionClienteNavigation.Comentario
                })
                .ToListAsync(cancellationToken);
        }

        return new CotizacionDetalleDto
        {
            Cotizacion = resumen,
            Versiones = versiones
        };
    }

    public async Task<ServiceResult<CotizacionResumenDto>> CreateAsync(
        CotizacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CotizacionValidator.ValidateCotizacion(request);
        if (!validation.IsValid)
            return ServiceResult<CotizacionResumenDto>.Invalid(validation);

        if (!await _context.OrdenesTrabajos.AnyAsync(
                o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken))
            return ServiceResult<CotizacionResumenDto>.NotFound("Orden de trabajo no encontrada.");

        if (request.IdDiagnostico.HasValue &&
            !await _context.Diagnosticos.AnyAsync(
                d => d.IdDiagnostico == request.IdDiagnostico &&
                     d.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken))
            return ServiceResult<CotizacionResumenDto>.NotFound(
                "El diagnóstico no existe o no pertenece a la orden indicada.");

        var elabora = await _context.Empleados
            .FirstOrDefaultAsync(e => e.IdEmpleado == request.IdEmpleadoElabora, cancellationToken);
        if (elabora is null)
            return ServiceResult<CotizacionResumenDto>.NotFound("Empleado que elabora no encontrado.");
        if (elabora.Estatus != "activo")
            return ServiceResult<CotizacionResumenDto>.Invalid("El empleado que elabora debe estar activo.");

        var folio = await FolioHelper.GenerarUnicoAsync(
            "CT",
            (candidate, token) => _context.Cotizaciones
                .AnyAsync(c => c.FolioCotizacion == candidate, token),
            cancellationToken);

        var cotizacion = new Cotizacione
        {
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdDiagnostico = request.IdDiagnostico,
            IdEmpleadoElabora = request.IdEmpleadoElabora,
            FolioCotizacion = folio,
            Estatus = "borrador",
            Notas = request.Notas?.Trim(),
            FechaCreacion = DateTime.UtcNow
        };

        _context.Cotizaciones.Add(cotizacion);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CotizacionResumenDto>.Ok(
            (await GetAsync(cotizacion.IdCotizacion, cancellationToken))!.Cotizacion);
    }

    public async Task<ServiceResult<CotizacionResumenDto>> ChangeStatusAsync(
        int idCotizacion, CotizacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CotizacionValidator.ValidateEstatus(request);
        if (!validation.IsValid)
            return ServiceResult<CotizacionResumenDto>.Invalid(validation);

        var cotizacion = await _context.Cotizaciones
            .FirstOrDefaultAsync(c => c.IdCotizacion == idCotizacion, cancellationToken);
        if (cotizacion is null)
            return ServiceResult<CotizacionResumenDto>.NotFound("Cotización no encontrada.");

        var estatus = request.Estatus.Trim().ToLowerInvariant();
        if (!CotizacionValidator.EsTransicionPermitida(cotizacion.Estatus, estatus))
            return ServiceResult<CotizacionResumenDto>.Conflict(
                $"No se puede pasar de '{cotizacion.Estatus}' a '{estatus}'.");

        if (estatus == "enviada" &&
            !await _context.VersionesCotizacions.AnyAsync(
                v => v.IdCotizacion == idCotizacion, cancellationToken))
            return ServiceResult<CotizacionResumenDto>.Conflict(
                "La cotización necesita al menos una versión antes de enviarse.");

        cotizacion.Estatus = estatus;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CotizacionResumenDto>.Ok(
            (await GetAsync(idCotizacion, cancellationToken))!.Cotizacion);
    }

    public async Task<ServiceResult<VersionCotizacionDto>> AddVersionAsync(
        int idCotizacion, VersionCotizacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = CotizacionValidator.ValidateVersion(request);
        if (!validation.IsValid)
            return ServiceResult<VersionCotizacionDto>.Invalid(validation);

        var cotizacion = await _context.Cotizaciones
            .FirstOrDefaultAsync(c => c.IdCotizacion == idCotizacion, cancellationToken);
        if (cotizacion is null)
            return ServiceResult<VersionCotizacionDto>.NotFound("Cotización no encontrada.");
        if (cotizacion.Estatus is not ("borrador" or "enviada"))
            return ServiceResult<VersionCotizacionDto>.Conflict(
                "Solo se pueden agregar versiones a cotizaciones en borrador o enviadas.");

        var ultima = await _context.VersionesCotizacions
            .Where(v => v.IdCotizacion == idCotizacion)
            .MaxAsync(v => (short?)v.NumeroVersion, cancellationToken) ?? 0;

        var detalles = new List<DetalleCotizacion>();
        decimal subtotal = 0m, descuentoTotal = 0m, impuestosTotal = 0m;

        // Precarga por lote para evitar consultas N+1 por cada línea.
        var impuestoIds = request.Detalles.Select(d => d.IdImpuesto).Distinct().ToList();
        var servicioIds = request.Detalles.Where(d => d.IdServicio.HasValue).Select(d => d.IdServicio!.Value).Distinct().ToList();
        var refaccionIds = request.Detalles.Where(d => d.IdRefaccion.HasValue).Select(d => d.IdRefaccion!.Value).Distinct().ToList();

        var impuestosMap = await _context.Impuestos
            .AsNoTracking()
            .Where(x => impuestoIds.Contains(x.IdImpuesto))
            .ToDictionaryAsync(x => x.IdImpuesto, cancellationToken);

        var serviciosExistentes = servicioIds.Count == 0
            ? new HashSet<int>()
            : (await _context.CatalogoServicios
                .AsNoTracking()
                .Where(s => servicioIds.Contains(s.IdServicio))
                .Select(s => s.IdServicio)
                .ToListAsync(cancellationToken)).ToHashSet();

        var refaccionesExistentes = refaccionIds.Count == 0
            ? new HashSet<int>()
            : (await _context.Refacciones
                .AsNoTracking()
                .Where(r => refaccionIds.Contains(r.IdRefaccion))
                .Select(r => r.IdRefaccion)
                .ToListAsync(cancellationToken)).ToHashSet();

        for (var i = 0; i < request.Detalles.Count; i++)
        {
            var item = request.Detalles[i];
            var prefijo = $"Detalle {i + 1}: ";

            if (!impuestosMap.TryGetValue(item.IdImpuesto, out var impuesto))
                return ServiceResult<VersionCotizacionDto>.NotFound(prefijo + "impuesto no encontrado.");

            if (item.IdServicio.HasValue && !serviciosExistentes.Contains(item.IdServicio.Value))
                return ServiceResult<VersionCotizacionDto>.NotFound(prefijo + "servicio no encontrado.");

            if (item.IdRefaccion.HasValue && !refaccionesExistentes.Contains(item.IdRefaccion.Value))
                return ServiceResult<VersionCotizacionDto>.NotFound(prefijo + "refacción no encontrada.");

            var bruto = item.Cantidad * item.PrecioUnitario;
            var descuento = bruto * item.DescuentoPct / 100m;
            var baseGravable = bruto - descuento;
            var impuestoImporte = impuesto.TipoFactor == "tasa" && impuesto.AplicaA == "traslado"
                ? baseGravable * impuesto.Tasa
                : 0m;

            subtotal += bruto;
            descuentoTotal += descuento;
            impuestosTotal += impuestoImporte;

            detalles.Add(new DetalleCotizacion
            {
                IdServicio = item.IdServicio,
                IdRefaccion = item.IdRefaccion,
                IdImpuesto = item.IdImpuesto,
                DescripcionConcepto = item.DescripcionConcepto?.Trim(),
                Cantidad = item.Cantidad,
                PrecioUnitario = item.PrecioUnitario,
                DescuentoPct = item.DescuentoPct
            });
        }

        subtotal = Math.Round(subtotal, 2);
        descuentoTotal = Math.Round(descuentoTotal, 2);
        impuestosTotal = Math.Round(impuestosTotal, 2);
        var total = Math.Round(subtotal - descuentoTotal + impuestosTotal, 2);

        var version = new VersionesCotizacion
        {
            IdCotizacion = idCotizacion,
            NumeroVersion = (short)(ultima + 1),
            MotivoVersion = request.MotivoVersion?.Trim(),
            FechaVersion = DateTime.UtcNow,
            FechaVigencia = request.FechaVigencia,
            Subtotal = subtotal,
            Descuento = descuentoTotal,
            ImpuestosTotal = impuestosTotal,
            Total = total
        };

        foreach (var detalle in detalles)
            version.DetalleCotizacions.Add(detalle);

        _context.VersionesCotizacions.Add(version);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<VersionCotizacionDto>.Ok(new VersionCotizacionDto
        {
            IdVersionCotizacion = version.IdVersionCotizacion,
            IdCotizacion = idCotizacion,
            NumeroVersion = version.NumeroVersion,
            MotivoVersion = version.MotivoVersion,
            FechaVersion = version.FechaVersion,
            FechaVigencia = version.FechaVigencia,
            Subtotal = version.Subtotal,
            Descuento = version.Descuento,
            ImpuestosTotal = version.ImpuestosTotal,
            Total = version.Total
        });
    }

    public async Task<ServiceResult<AutorizacionCotizacionDto>> AddAutorizacionAsync(
        int idCotizacion, int idVersion, AutorizacionCotizacionSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = CotizacionValidator.ValidateAutorizacion(request);
        if (!validation.IsValid)
            return ServiceResult<AutorizacionCotizacionDto>.Invalid(validation);

        var cotizacion = await _context.Cotizaciones
            .FirstOrDefaultAsync(c => c.IdCotizacion == idCotizacion, cancellationToken);
        if (cotizacion is null)
            return ServiceResult<AutorizacionCotizacionDto>.NotFound("Cotización no encontrada.");

        if (cotizacion.Estatus != "enviada")
            return ServiceResult<AutorizacionCotizacionDto>.Conflict(
                "Solo se puede registrar la autorización del cliente cuando la cotización está enviada.");

        var version = await _context.VersionesCotizacions
            .FirstOrDefaultAsync(v => v.IdVersionCotizacion == idVersion && v.IdCotizacion == idCotizacion,
                cancellationToken);
        if (version is null)
            return ServiceResult<AutorizacionCotizacionDto>.NotFound(
                "La versión no existe o no pertenece a la cotización.");

        if (await _context.AutorizacionesCotizacions.AnyAsync(
                a => a.IdVersionCotizacion == idVersion, cancellationToken))
            return ServiceResult<AutorizacionCotizacionDto>.Conflict(
                "La versión ya tiene una autorización registrada.");

        var decision = request.Decision.Trim().ToLowerInvariant();
        var autorizacionCliente = new AutorizacionesCliente
        {
            IdOrdenTrabajo = cotizacion.IdOrdenTrabajo,
            TipoAutorizacion = "cotizacion",
            NombreAutoriza = request.NombreQuienAutoriza.Trim(),
            Medio = request.Medio.Trim().ToLowerInvariant(),
            Estatus = decision == "rechazada" ? "rechazada" : "otorgada",
            FechaSolicitud = DateTime.UtcNow,
            FechaRespuesta = DateTime.UtcNow,
            Comentario = request.Comentario?.Trim()
        };

        var autorizacion = new AutorizacionesCotizacion
        {
            IdVersionCotizacion = idVersion,
            IdAutorizacionClienteNavigation = autorizacionCliente,
            Decision = decision,
            AlcanceAprobado = request.AlcanceAprobado?.Trim(),
            NombreQuienAutoriza = request.NombreQuienAutoriza.Trim(),
            FechaDecision = DateTime.UtcNow
        };

        _context.AutorizacionesCotizacions.Add(autorizacion);

        cotizacion.Estatus = decision switch
        {
            "aprobada" => "aceptada",
            "rechazada" => "rechazada",
            _ => "enviada"
        };

        // Operación atómica: inserta autorizaciones_cliente, autorizaciones_cotizacion y actualiza cotizaciones en una sola transacción.
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<AutorizacionCotizacionDto>.Ok(new AutorizacionCotizacionDto
        {
            IdAutorizacionCotizacion = autorizacion.IdAutorizacionCotizacion,
            IdVersionCotizacion = idVersion,
            IdAutorizacionCliente = autorizacionCliente.IdAutorizacionCliente,
            Decision = autorizacion.Decision,
            AlcanceAprobado = autorizacion.AlcanceAprobado,
            NombreQuienAutoriza = autorizacion.NombreQuienAutoriza,
            FechaDecision = autorizacion.FechaDecision,
            Medio = autorizacionCliente.Medio,
            EstatusAutorizacion = autorizacionCliente.Estatus,
            Comentario = autorizacionCliente.Comentario
        });
    }
}
