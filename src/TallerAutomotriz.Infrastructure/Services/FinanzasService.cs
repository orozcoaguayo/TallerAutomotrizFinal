using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Módulos de Caja, Pagos y Facturación interna.
/// </summary>
public sealed class FinanzasService : IFinanzasService
{
    private const int MaxPageSize = 100;
    private static readonly string[] TiposMovCaja = { "ingreso", "egreso", "retiro_parcial", "deposito_fondo" };
    private static readonly string[] TiposPago = { "anticipo", "parcial", "liquidacion" };
    private static readonly string[] EstatusFactura = { "borrador", "timbrada", "cancelada" };

    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public FinanzasService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<IReadOnlyList<CajaDto>> ListCajasAsync(CancellationToken cancellationToken = default)
        => await _context.Cajas
            .AsNoTracking()
            .OrderBy(c => c.NombreCaja)
            .Select(c => new CajaDto
            {
                IdCaja = c.IdCaja,
                ClaveCaja = c.ClaveCaja,
                NombreCaja = c.NombreCaja,
                UbicacionFisica = c.UbicacionFisica,
                FondoFijo = c.FondoFijo,
                Activa = c.Activa
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MetodoPagoDto>> ListMetodosPagoAsync(CancellationToken cancellationToken = default)
        => await _context.MetodosPagos
            .AsNoTracking()
            .Where(m => m.Activo)
            .OrderBy(m => m.NombreMetodo)
            .Select(m => new MetodoPagoDto
            {
                IdMetodoPago = m.IdMetodoPago,
                ClaveMetodo = m.ClaveMetodo,
                NombreMetodo = m.NombreMetodo,
                ClaveSatFormaPago = m.ClaveSatFormaPago,
                RequiereReferencia = m.RequiereReferencia,
                AfectaEfectivoCaja = m.AfectaEfectivoCaja,
                Activo = m.Activo
            })
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<TurnoCajaDto>> ListTurnosCajaAsync(
        string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.TurnosCajas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(t => t.Estatus == estatus.Trim().ToLowerInvariant());

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.FechaApertura)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(t => new TurnoCajaDto
            {
                IdTurnoCaja = t.IdTurnoCaja,
                IdCaja = t.IdCaja,
                NombreCaja = t.IdCajaNavigation.NombreCaja,
                IdEmpleadoCajero = t.IdEmpleadoCajero,
                NombreCajero = (t.IdEmpleadoCajeroNavigation.Nombre + " " + t.IdEmpleadoCajeroNavigation.ApellidoPaterno).Trim(),
                FechaApertura = t.FechaApertura,
                FechaCierre = t.FechaCierre,
                FondoInicial = t.FondoInicial,
                EfectivoDeclaradoCierre = t.EfectivoDeclaradoCierre,
                TotalIngresos = t.MovimientosCajas
                    .Where(m => m.TipoMovimiento == "ingreso" || m.TipoMovimiento == "deposito_fondo")
                    .Sum(m => (decimal?)m.Monto) ?? 0m,
                TotalEgresos = t.MovimientosCajas
                    .Where(m => m.TipoMovimiento == "egreso" || m.TipoMovimiento == "retiro_parcial")
                    .Sum(m => (decimal?)m.Monto) ?? 0m,
                Estatus = t.Estatus
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<TurnoCajaDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<TurnoCajaDto>> OpenTurnoCajaAsync(
        TurnoCajaOpenRequest request, CancellationToken cancellationToken = default)
    {
        if (request.IdCaja <= 0 || request.IdEmpleadoCajero <= 0)
            return ServiceResult<TurnoCajaDto>.Invalid("IdCaja e IdEmpleadoCajero son obligatorios.");
        if (request.FondoInicial < 0)
            return ServiceResult<TurnoCajaDto>.Invalid("FondoInicial no puede ser negativo.");

        if (!await _context.Cajas.AnyAsync(c => c.IdCaja == request.IdCaja && c.Activa, cancellationToken))
            return ServiceResult<TurnoCajaDto>.NotFound("Caja no encontrada o inactiva.");
        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoCajero && e.Estatus == "activo", cancellationToken))
            return ServiceResult<TurnoCajaDto>.Invalid("Cajero no encontrado o inactivo.");

        if (await _context.TurnosCajas.AnyAsync(t => t.IdCaja == request.IdCaja && t.Estatus == "abierto", cancellationToken))
            return ServiceResult<TurnoCajaDto>.Conflict("La caja ya tiene un turno abierto.");

        var turno = new TurnosCaja
        {
            IdCaja = request.IdCaja,
            IdEmpleadoCajero = request.IdEmpleadoCajero,
            FechaApertura = DateTime.UtcNow,
            FondoInicial = request.FondoInicial,
            Estatus = "abierto"
        };

        _context.TurnosCajas.Add(turno);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("turnos_caja", turno.IdTurnoCaja.ToString(), "INSERT", null,
            new { turno.IdCaja, turno.IdEmpleadoCajero, turno.FondoInicial }, cancellationToken: cancellationToken);

        var list = await ListTurnosCajaAsync(null, 1, 5, cancellationToken);
        return ServiceResult<TurnoCajaDto>.Ok(list.Items.First(x => x.IdTurnoCaja == turno.IdTurnoCaja));
    }

    public async Task<ServiceResult<TurnoCajaDto>> CloseTurnoCajaAsync(
        int idTurnoCaja, TurnoCajaCloseRequest request, CancellationToken cancellationToken = default)
    {
        if (request.EfectivoDeclaradoCierre < 0)
            return ServiceResult<TurnoCajaDto>.Invalid("EfectivoDeclaradoCierre no puede ser negativo.");

        var est = string.IsNullOrWhiteSpace(request.Estatus) ? "cerrado" : request.Estatus.Trim().ToLowerInvariant();
        if (est is not ("cerrado" or "arqueado"))
            return ServiceResult<TurnoCajaDto>.Invalid("Estatus de cierre debe ser 'cerrado' o 'arqueado'.");

        var turno = await _context.TurnosCajas.FindAsync(new object[] { idTurnoCaja }, cancellationToken);
        if (turno is null)
            return ServiceResult<TurnoCajaDto>.NotFound("Turno de caja no encontrado.");
        if (turno.Estatus != "abierto")
            return ServiceResult<TurnoCajaDto>.Conflict("El turno de caja ya está cerrado.");

        turno.EfectivoDeclaradoCierre = request.EfectivoDeclaradoCierre;
        turno.FechaCierre = DateTime.UtcNow;
        turno.Estatus = est;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("turnos_caja", idTurnoCaja.ToString(), "UPDATE", null,
            new { turno.Estatus, turno.EfectivoDeclaradoCierre }, cancellationToken: cancellationToken);

        var list = await ListTurnosCajaAsync(null, 1, 10, cancellationToken);
        var dto = list.Items.FirstOrDefault(x => x.IdTurnoCaja == idTurnoCaja)
            ?? new TurnoCajaDto { IdTurnoCaja = idTurnoCaja, Estatus = turno.Estatus, FechaCierre = turno.FechaCierre };
        return ServiceResult<TurnoCajaDto>.Ok(dto);
    }

    public async Task<PagedResult<MovimientoCajaDto>> ListMovimientosCajaAsync(
        int? idTurnoCaja, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.MovimientosCajas.AsNoTracking().AsQueryable();
        if (idTurnoCaja.HasValue)
            query = query.Where(m => m.IdTurnoCaja == idTurnoCaja.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.FechaMovimiento)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(m => new MovimientoCajaDto
            {
                IdMovimientoCaja = m.IdMovimientoCaja,
                IdTurnoCaja = m.IdTurnoCaja,
                IdPago = m.IdPago,
                TipoMovimiento = m.TipoMovimiento,
                Concepto = m.Concepto,
                Monto = m.Monto,
                FechaMovimiento = m.FechaMovimiento
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<MovimientoCajaDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<MovimientoCajaDto>> CreateMovimientoCajaAsync(
        MovimientoCajaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoMovimiento?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposMovCaja.Contains(tipo))
            return ServiceResult<MovimientoCajaDto>.Invalid("TipoMovimiento debe ser 'ingreso', 'egreso', 'retiro_parcial' o 'deposito_fondo'.");
        if (string.IsNullOrWhiteSpace(request.Concepto) || request.Concepto.Trim().Length > 150)
            return ServiceResult<MovimientoCajaDto>.Invalid("Concepto es obligatorio (máx. 150).");
        if (request.Monto <= 0)
            return ServiceResult<MovimientoCajaDto>.Invalid("Monto debe ser mayor a 0.");

        var turno = await _context.TurnosCajas.FindAsync(new object[] { request.IdTurnoCaja }, cancellationToken);
        if (turno is null)
            return ServiceResult<MovimientoCajaDto>.NotFound("Turno de caja no encontrado.");
        if (turno.Estatus != "abierto")
            return ServiceResult<MovimientoCajaDto>.Conflict("Solo se pueden registrar movimientos en un turno de caja abierto.");

        var entity = new MovimientosCaja
        {
            IdTurnoCaja = request.IdTurnoCaja,
            TipoMovimiento = tipo,
            Concepto = request.Concepto.Trim(),
            Monto = request.Monto,
            FechaMovimiento = DateTime.UtcNow
        };
        _context.MovimientosCajas.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<MovimientoCajaDto>.Ok(new MovimientoCajaDto
        {
            IdMovimientoCaja = entity.IdMovimientoCaja,
            IdTurnoCaja = entity.IdTurnoCaja,
            TipoMovimiento = entity.TipoMovimiento,
            Concepto = entity.Concepto,
            Monto = entity.Monto,
            FechaMovimiento = entity.FechaMovimiento
        });
    }

    public async Task<PagedResult<PagoDto>> ListPagosAsync(
        string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Pagos.AsNoTracking().AsQueryable();
        if (idOrdenTrabajo.HasValue)
            query = query.Where(p => p.IdOrdenTrabajo == idOrdenTrabajo.Value);
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(p => p.Estatus == estatus.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.FolioRecibo.ToUpper().Contains(term) ||
                p.IdClienteNavigation.NombreRazonSocial.ToUpper().Contains(term) ||
                p.IdOrdenTrabajoNavigation.FolioOrden.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(p => p.FechaPago)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(p => new PagoDto
            {
                IdPago = p.IdPago,
                IdCliente = p.IdCliente,
                NombreCliente = p.IdClienteNavigation.NombreRazonSocial,
                IdOrdenTrabajo = p.IdOrdenTrabajo,
                FolioOrden = p.IdOrdenTrabajoNavigation.FolioOrden,
                IdFactura = p.IdFactura,
                IdTurnoCaja = p.IdTurnoCaja,
                FolioRecibo = p.FolioRecibo,
                TipoPago = p.TipoPago,
                Estatus = p.Estatus,
                Observaciones = p.Observaciones,
                FechaPago = p.FechaPago,
                MontoTotal = p.DetallePagos.Sum(d => (decimal?)d.Monto) ?? 0m,
                Detalles = p.DetallePagos.Select(d => new DetallePagoDto
                {
                    IdDetallePago = d.IdDetallePago,
                    IdMetodoPago = d.IdMetodoPago,
                    NombreMetodo = d.IdMetodoPagoNavigation.NombreMetodo,
                    Monto = d.Monto,
                    Referencia = d.Referencia,
                    UltimosDigitosTarjeta = d.UltimosDigitosTarjeta,
                    Banco = d.Banco
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<PagoDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<PagoDto?> GetPagoAsync(int idPago, CancellationToken cancellationToken = default)
        => await _context.Pagos
            .AsNoTracking()
            .Where(p => p.IdPago == idPago)
            .Select(p => new PagoDto
            {
                IdPago = p.IdPago,
                IdCliente = p.IdCliente,
                NombreCliente = p.IdClienteNavigation.NombreRazonSocial,
                IdOrdenTrabajo = p.IdOrdenTrabajo,
                FolioOrden = p.IdOrdenTrabajoNavigation.FolioOrden,
                IdFactura = p.IdFactura,
                IdTurnoCaja = p.IdTurnoCaja,
                FolioRecibo = p.FolioRecibo,
                TipoPago = p.TipoPago,
                Estatus = p.Estatus,
                Observaciones = p.Observaciones,
                FechaPago = p.FechaPago,
                MontoTotal = p.DetallePagos.Sum(d => (decimal?)d.Monto) ?? 0m,
                Detalles = p.DetallePagos.Select(d => new DetallePagoDto
                {
                    IdDetallePago = d.IdDetallePago,
                    IdMetodoPago = d.IdMetodoPago,
                    NombreMetodo = d.IdMetodoPagoNavigation.NombreMetodo,
                    Monto = d.Monto,
                    Referencia = d.Referencia,
                    UltimosDigitosTarjeta = d.UltimosDigitosTarjeta,
                    Banco = d.Banco
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<PagoDto>> CreatePagoAsync(
        PagoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var tipo = request.TipoPago?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!TiposPago.Contains(tipo))
            return ServiceResult<PagoDto>.Invalid("TipoPago debe ser 'anticipo', 'parcial' o 'liquidacion'.");
        if (request.IdCliente <= 0 || request.IdOrdenTrabajo <= 0 || request.IdTurnoCaja <= 0)
            return ServiceResult<PagoDto>.Invalid("Cliente, orden de trabajo y turno de caja son obligatorios.");
        if (request.Detalles is null || request.Detalles.Count == 0)
            return ServiceResult<PagoDto>.Invalid("Debe indicar al menos una forma de pago.");

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == request.IdCliente, cancellationToken))
            return ServiceResult<PagoDto>.NotFound("Cliente no encontrado.");

        var orden = await _context.OrdenesTrabajos.AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken);
        if (orden is null)
            return ServiceResult<PagoDto>.NotFound("Orden de trabajo no encontrada.");

        var turno = await _context.TurnosCajas.FindAsync(new object[] { request.IdTurnoCaja }, cancellationToken);
        if (turno is null)
            return ServiceResult<PagoDto>.NotFound("Turno de caja no encontrado.");
        if (turno.Estatus != "abierto")
            return ServiceResult<PagoDto>.Conflict("El turno de caja seleccionado no está abierto.");

        if (request.IdFactura.HasValue &&
            !await _context.Facturas.AnyAsync(f => f.IdFactura == request.IdFactura.Value && f.Estatus != "cancelada", cancellationToken))
            return ServiceResult<PagoDto>.Invalid("Factura no encontrada o cancelada.");

        var metodoIds = request.Detalles.Select(d => d.IdMetodoPago).Distinct().ToList();
        var metodos = await _context.MetodosPagos
            .AsNoTracking()
            .Where(m => metodoIds.Contains(m.IdMetodoPago) && m.Activo)
            .ToDictionaryAsync(m => m.IdMetodoPago, cancellationToken);

        foreach (var d in request.Detalles)
        {
            if (d.Monto <= 0)
                return ServiceResult<PagoDto>.Invalid("Cada monto de pago debe ser mayor a 0.");
            if (!metodos.TryGetValue(d.IdMetodoPago, out var metodo))
                return ServiceResult<PagoDto>.Invalid($"Método de pago {d.IdMetodoPago} no encontrado o inactivo.");
            if (metodo.RequiereReferencia && string.IsNullOrWhiteSpace(d.Referencia))
                return ServiceResult<PagoDto>.Invalid($"El método '{metodo.NombreMetodo}' requiere referencia.");
        }

        var folio = await FolioHelper.GenerarUnicoAsync(
            "PG",
            (v, ct) => _context.Pagos.AnyAsync(p => p.FolioRecibo == v, ct),
            cancellationToken);

        var ahora = DateTime.UtcNow;
        var pago = new Pago
        {
            IdCliente = request.IdCliente,
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdFactura = request.IdFactura,
            IdTurnoCaja = request.IdTurnoCaja,
            FolioRecibo = folio,
            TipoPago = tipo,
            Estatus = "aplicado",
            Observaciones = request.Observaciones?.Trim(),
            FechaPago = ahora
        };

        decimal totalPago = 0m;
        foreach (var d in request.Detalles)
        {
            totalPago += d.Monto;
            pago.DetallePagos.Add(new DetallePago
            {
                IdMetodoPago = d.IdMetodoPago,
                Monto = d.Monto,
                Referencia = d.Referencia?.Trim(),
                UltimosDigitosTarjeta = d.UltimosDigitosTarjeta?.Trim(),
                Banco = d.Banco?.Trim()
            });
        }

        // Movimiento de ingreso en caja en la misma transacción atómica
        pago.MovimientosCajas.Add(new MovimientosCaja
        {
            IdTurnoCaja = request.IdTurnoCaja,
            TipoMovimiento = "ingreso",
            Concepto = $"Pago {folio} · Orden {orden.FolioOrden}",
            Monto = totalPago,
            FechaMovimiento = ahora
        });

        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("pagos", pago.IdPago.ToString(), "INSERT", null,
            new { pago.FolioRecibo, pago.IdOrdenTrabajo, totalPago }, cancellationToken: cancellationToken);

        return ServiceResult<PagoDto>.Ok((await GetPagoAsync(pago.IdPago, cancellationToken))!);
    }

    public async Task<ServiceResult<PagoDto>> CancelPagoAsync(int idPago, CancellationToken cancellationToken = default)
    {
        var pago = await _context.Pagos.FindAsync(new object[] { idPago }, cancellationToken);
        if (pago is null)
            return ServiceResult<PagoDto>.NotFound("Pago no encontrado.");
        if (pago.Estatus == "cancelado")
            return ServiceResult<PagoDto>.Conflict("El pago ya está cancelado.");

        pago.Estatus = "cancelado";
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("pagos", idPago.ToString(), "UPDATE", null, new { pago.Estatus }, cancellationToken: cancellationToken);
        return ServiceResult<PagoDto>.Ok((await GetPagoAsync(idPago, cancellationToken))!);
    }

    public async Task<PagedResult<FacturaDto>> ListFacturasAsync(
        string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Facturas.AsNoTracking().AsQueryable();
        if (idOrdenTrabajo.HasValue)
            query = query.Where(f => f.IdOrdenTrabajo == idOrdenTrabajo.Value);
        if (!string.IsNullOrWhiteSpace(estatus))
            query = query.Where(f => f.Estatus == estatus.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(f =>
                f.Serie.ToUpper().Contains(term) ||
                f.IdClienteNavigation.NombreRazonSocial.ToUpper().Contains(term) ||
                f.IdOrdenTrabajoNavigation.FolioOrden.ToUpper().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(f => f.FechaEmision)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(f => new FacturaDto
            {
                IdFactura = f.IdFactura,
                IdCliente = f.IdCliente,
                NombreCliente = f.IdClienteNavigation.NombreRazonSocial,
                IdOrdenTrabajo = f.IdOrdenTrabajo,
                FolioOrden = f.IdOrdenTrabajoNavigation.FolioOrden,
                IdEmpleadoEmite = f.IdEmpleadoEmite,
                NombreEmpleado = (f.IdEmpleadoEmiteNavigation.Nombre + " " + f.IdEmpleadoEmiteNavigation.ApellidoPaterno).Trim(),
                UuidCfdi = f.UuidCfdi,
                Serie = f.Serie,
                Folio = f.Folio,
                UsoCfdi = f.UsoCfdi,
                MetodoPagoSat = f.MetodoPagoSat,
                Moneda = f.Moneda,
                Subtotal = f.Subtotal,
                Descuento = f.Descuento,
                ImpuestosTrasladados = f.ImpuestosTrasladados,
                Total = f.Total,
                Estatus = f.Estatus,
                FechaEmision = f.FechaEmision,
                FechaTimbrado = f.FechaTimbrado
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<FacturaDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<FacturaDto?> GetFacturaAsync(int idFactura, CancellationToken cancellationToken = default)
        => await _context.Facturas
            .AsNoTracking()
            .Where(f => f.IdFactura == idFactura)
            .Select(f => new FacturaDto
            {
                IdFactura = f.IdFactura,
                IdCliente = f.IdCliente,
                NombreCliente = f.IdClienteNavigation.NombreRazonSocial,
                IdOrdenTrabajo = f.IdOrdenTrabajo,
                FolioOrden = f.IdOrdenTrabajoNavigation.FolioOrden,
                IdEmpleadoEmite = f.IdEmpleadoEmite,
                NombreEmpleado = (f.IdEmpleadoEmiteNavigation.Nombre + " " + f.IdEmpleadoEmiteNavigation.ApellidoPaterno).Trim(),
                UuidCfdi = f.UuidCfdi,
                Serie = f.Serie,
                Folio = f.Folio,
                UsoCfdi = f.UsoCfdi,
                MetodoPagoSat = f.MetodoPagoSat,
                Moneda = f.Moneda,
                Subtotal = f.Subtotal,
                Descuento = f.Descuento,
                ImpuestosTrasladados = f.ImpuestosTrasladados,
                Total = f.Total,
                Estatus = f.Estatus,
                FechaEmision = f.FechaEmision,
                FechaTimbrado = f.FechaTimbrado,
                Detalles = f.DetalleFacturas.Select(d => new DetalleFacturaDto
                {
                    IdDetalleFactura = d.IdDetalleFactura,
                    IdServicio = d.IdServicio,
                    IdRefaccion = d.IdRefaccion,
                    IdUnidadMedida = d.IdUnidadMedida,
                    IdImpuesto = d.IdImpuesto,
                    ClaveProdServSat = d.ClaveProdServSat,
                    Descripcion = d.Descripcion,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Descuento = d.Descuento
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ServiceResult<FacturaDto>> CreateFacturaAsync(
        FacturaCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.IdCliente <= 0 || request.IdOrdenTrabajo <= 0 || request.IdEmpleadoEmite <= 0)
            return ServiceResult<FacturaDto>.Invalid("Cliente, orden de trabajo y empleado emisor son obligatorios.");
        if (request.Detalles is null || request.Detalles.Count == 0)
            return ServiceResult<FacturaDto>.Invalid("Debe incluir al menos un concepto en la factura.");

        var metodoSat = request.MetodoPagoSat?.Trim().ToUpperInvariant() ?? "PUE";
        if (metodoSat is not ("PUE" or "PPD"))
            return ServiceResult<FacturaDto>.Invalid("MetodoPagoSat debe ser 'PUE' o 'PPD'.");

        if (!await _context.Clientes.AnyAsync(c => c.IdCliente == request.IdCliente, cancellationToken))
            return ServiceResult<FacturaDto>.NotFound("Cliente no encontrado.");
        if (!await _context.OrdenesTrabajos.AnyAsync(o => o.IdOrdenTrabajo == request.IdOrdenTrabajo, cancellationToken))
            return ServiceResult<FacturaDto>.NotFound("Orden de trabajo no encontrada.");
        if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleadoEmite && e.Estatus == "activo", cancellationToken))
            return ServiceResult<FacturaDto>.Invalid("Empleado emisor no encontrado o inactivo.");

        var impuestoIds = request.Detalles.Select(d => d.IdImpuesto).Distinct().ToList();
        var impuestosMap = await _context.Impuestos
            .AsNoTracking()
            .Where(i => impuestoIds.Contains(i.IdImpuesto))
            .ToDictionaryAsync(i => i.IdImpuesto, cancellationToken);

        decimal subtotal = 0m, descuentoTotal = 0m, impuestosTotal = 0m;
        var detalles = new List<DetalleFactura>();

        foreach (var d in request.Detalles)
        {
            if (d.Cantidad <= 0 || d.PrecioUnitario < 0 || d.Descuento < 0)
                return ServiceResult<FacturaDto>.Invalid("Cantidad > 0, PrecioUnitario >= 0 y Descuento >= 0.");
            if (string.IsNullOrWhiteSpace(d.Descripcion))
                return ServiceResult<FacturaDto>.Invalid("La descripción de cada concepto es obligatoria.");
            if (!impuestosMap.TryGetValue(d.IdImpuesto, out var imp))
                return ServiceResult<FacturaDto>.NotFound($"Impuesto {d.IdImpuesto} no encontrado.");
            if (!await _context.UnidadesMedida.AnyAsync(u => u.IdUnidadMedida == d.IdUnidadMedida, cancellationToken))
                return ServiceResult<FacturaDto>.NotFound($"Unidad de medida {d.IdUnidadMedida} no encontrada.");

            var importe = d.Cantidad * d.PrecioUnitario;
            var baseGravable = Math.Max(0m, importe - d.Descuento);
            var iva = imp.TipoFactor == "tasa" && imp.AplicaA == "traslado" ? baseGravable * imp.Tasa : 0m;

            subtotal += importe;
            descuentoTotal += d.Descuento;
            impuestosTotal += iva;

            detalles.Add(new DetalleFactura
            {
                IdServicio = d.IdServicio,
                IdRefaccion = d.IdRefaccion,
                IdUnidadMedida = d.IdUnidadMedida,
                IdImpuesto = d.IdImpuesto,
                ClaveProdServSat = string.IsNullOrWhiteSpace(d.ClaveProdServSat) ? "78181500" : d.ClaveProdServSat.Trim(),
                Descripcion = d.Descripcion.Trim(),
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Descuento = d.Descuento
            });
        }

        var serie = string.IsNullOrWhiteSpace(request.Serie) ? "A" : request.Serie.Trim().ToUpperInvariant();
        if (serie.Length > 10) serie = serie[..10];
        var nextFolio = (await _context.Facturas
            .Where(f => f.Serie == serie)
            .MaxAsync(f => (int?)f.Folio, cancellationToken) ?? 0) + 1;

        var usoCfdi = string.IsNullOrWhiteSpace(request.UsoCfdi) ? "G03" : request.UsoCfdi.Trim().ToUpperInvariant();
        if (usoCfdi.Length > 4) usoCfdi = usoCfdi[..4];

        var moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        if (moneda.Length > 3) moneda = moneda[..3];

        subtotal = Math.Round(subtotal, 2);
        descuentoTotal = Math.Round(descuentoTotal, 2);
        impuestosTotal = Math.Round(impuestosTotal, 2);
        var total = Math.Round(subtotal - descuentoTotal + impuestosTotal, 2);

        var factura = new Factura
        {
            IdCliente = request.IdCliente,
            IdOrdenTrabajo = request.IdOrdenTrabajo,
            IdEmpleadoEmite = request.IdEmpleadoEmite,
            Serie = serie,
            Folio = nextFolio,
            UsoCfdi = usoCfdi,
            MetodoPagoSat = metodoSat,
            Moneda = moneda,
            Subtotal = subtotal,
            Descuento = descuentoTotal,
            ImpuestosTrasladados = impuestosTotal,
            Total = total,
            Estatus = "borrador",
            FechaEmision = DateTime.UtcNow
        };

        foreach (var det in detalles)
            factura.DetalleFacturas.Add(det);

        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("facturas", factura.IdFactura.ToString(), "INSERT", null,
            new { factura.Serie, factura.Folio, factura.Total }, cancellationToken: cancellationToken);

        return ServiceResult<FacturaDto>.Ok((await GetFacturaAsync(factura.IdFactura, cancellationToken))!);
    }

    public async Task<ServiceResult<FacturaDto>> ChangeFacturaEstatusAsync(
        int idFactura, string estatus, CancellationToken cancellationToken = default)
    {
        var nuevo = estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusFactura.Contains(nuevo))
            return ServiceResult<FacturaDto>.Invalid("Estatus debe ser 'borrador', 'timbrada' o 'cancelada'.");

        var factura = await _context.Facturas.FindAsync(new object[] { idFactura }, cancellationToken);
        if (factura is null)
            return ServiceResult<FacturaDto>.NotFound("Factura no encontrada.");
        if (factura.Estatus == "cancelada")
            return ServiceResult<FacturaDto>.Conflict("Una factura cancelada no puede modificarse.");

        factura.Estatus = nuevo;
        if (nuevo == "timbrada")
        {
            factura.UuidCfdi ??= Guid.NewGuid().ToString().ToUpperInvariant();
            factura.FechaTimbrado ??= DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _audit.LogChangeAsync("facturas", idFactura.ToString(), "UPDATE", null,
            new { factura.Estatus, factura.UuidCfdi }, cancellationToken: cancellationToken);

        return ServiceResult<FacturaDto>.Ok((await GetFacturaAsync(idFactura, cancellationToken))!);
    }
}
