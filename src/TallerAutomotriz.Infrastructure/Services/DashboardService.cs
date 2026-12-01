using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly TallerAutomotrizDbContext _db;

    public DashboardService(TallerAutomotrizDbContext db) => _db = db;

    public async Task<DashboardDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var tomorrowUtc = todayUtc.AddDays(1);

        var clientes = await _db.Clientes.AsNoTracking().CountAsync(c => c.Activo, cancellationToken);
        var vehiculos = await _db.Vehiculos.AsNoTracking().CountAsync(v => v.Activo, cancellationToken);
        var citasHoy = await _db.Citas.AsNoTracking()
            .CountAsync(c => c.FechaHoraProgramada >= todayUtc && c.FechaHoraProgramada < tomorrowUtc, cancellationToken);
        var citasPendientes = await _db.Citas.AsNoTracking()
            .CountAsync(c => c.Estatus == "programada" || c.Estatus == "confirmada", cancellationToken);
        var ordenesActivas = await _db.OrdenesTrabajos.AsNoTracking()
            .CountAsync(o => !o.IdEstadoOrdenNavigation.EsFinal, cancellationToken);

        var operacionesEnProceso = await _db.OperacionesReparacions.AsNoTracking()
            .CountAsync(op => op.Estatus == "en_proceso", cancellationToken);
        var serviciosEnProceso = await _db.OrdenServicios.AsNoTracking()
            .CountAsync(s => s.Estatus == "en_proceso", cancellationToken);
        var reparacionesEnProceso = operacionesEnProceso > 0 ? operacionesEnProceso : serviciosEnProceso;

        // Vehículos entregados/finalizados (basado en es_final, excluyendo cancelaciones).
        var vehiculosEntregados = await _db.OrdenesTrabajos.AsNoTracking()
            .Where(o => o.IdEstadoOrdenNavigation.EsFinal &&
                        !o.IdEstadoOrdenNavigation.ClaveEstado.ToLower().Contains("cancel"))
            .Select(o => o.IdRecepcionNavigation.IdVehiculo)
            .Distinct()
            .CountAsync(cancellationToken);

        var inventarioDisponible = await _db.Existencias.AsNoTracking()
            .SumAsync(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada), cancellationToken) ?? 0m;

        var productosBajos = await _db.Refacciones.AsNoTracking()
            .Where(r => r.Activo &&
                        ((r.Existencia.Sum(e => (decimal?)(e.CantidadDisponible - e.CantidadReservada)) ?? 0m) <= r.StockMinimo))
            .CountAsync(cancellationToken);

        var ingresosRegistrados = await (from pago in _db.Pagos.AsNoTracking()
                                         join detalle in _db.DetallePagos.AsNoTracking() on pago.IdPago equals detalle.IdPago
                                         where pago.FechaPago >= todayUtc && pago.FechaPago < tomorrowUtc && pago.Estatus == "aplicado"
                                         select (decimal?)detalle.Monto)
            .SumAsync(cancellationToken) ?? 0m;

        var garantiasVigentes = await _db.Garantias.AsNoTracking()
            .CountAsync(g => g.Estatus == "vigente", cancellationToken);

        var comprasPendientes = await _db.OrdenesCompras.AsNoTracking()
            .CountAsync(oc => oc.Estatus == "emitida" || oc.Estatus == "parcial", cancellationToken);

        var recordatoriosPendientes = await _db.RecordatoriosClientes.AsNoTracking()
            .CountAsync(r => r.Estatus == "programado", cancellationToken);

        return new DashboardDto
        {
            Fecha = todayUtc,
            TotalClientes = clientes,
            TotalVehiculos = vehiculos,
            CitasHoy = citasHoy,
            CitasPendientes = citasPendientes,
            OrdenesActivas = ordenesActivas,
            ReparacionesEnProceso = reparacionesEnProceso,
            VehiculosEntregados = vehiculosEntregados,
            InventarioDisponible = inventarioDisponible,
            ProductosBajos = productosBajos,
            IngresosRegistrados = ingresosRegistrados,
            GarantiasVigentes = garantiasVigentes,
            ComprasPendientes = comprasPendientes,
            RecordatoriosPendientes = recordatoriosPendientes
        };
    }
}
