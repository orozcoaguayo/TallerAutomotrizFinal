using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/reportes")]
[Authorize]
public sealed class ReportesController : ControllerBase
{
    private readonly IReportesNotificacionesService _service;
    private readonly IAuditService _audit;
    private readonly ICurrentUserService _currentUser;

    public ReportesController(
        IReportesNotificacionesService service,
        IAuditService audit,
        ICurrentUserService currentUser)
    {
        _service = service;
        _audit = audit;
        _currentUser = currentUser;
    }

    [HttpGet("ordenes")]
    [Authorize(Policy = "Permiso:reportes:leer")]
    public async Task<IActionResult> ReporteOrdenes(
        [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] int? idEstadoOrden,
        CancellationToken cancellationToken = default)
        => Ok(await _service.GetReporteOrdenesAsync(desde, hasta, idEstadoOrden, cancellationToken));

    [HttpGet("ordenes/csv")]
    [Authorize(Policy = "Permiso:reportes:exportar")]
    public async Task<IActionResult> ExportOrdenesCsv(
        [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] int? idEstadoOrden,
        CancellationToken cancellationToken = default)
    {
        var rows = await _service.GetReporteOrdenesAsync(desde, hasta, idEstadoOrden, cancellationToken);
        var csv = _service.BuildCsv(rows, new (string, Func<ReporteOrdenItemDto, object?>)[]
        {
            ("Folio", r => r.FolioOrden),
            ("FechaApertura", r => r.FechaApertura),
            ("FechaCierre", r => r.FechaCierre),
            ("Estado", r => r.Estado),
            ("Tipo", r => r.TipoOrden),
            ("Prioridad", r => r.Prioridad),
            ("Cliente", r => r.Cliente),
            ("VIN", r => r.VehiculoVin),
            ("Asesor", r => r.Asesor),
            ("TotalPagado", r => r.TotalPagado)
        });
        await LogExportAsync("reporte_ordenes", cancellationToken);
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(),
            "text/csv; charset=utf-8", $"reporte-ordenes-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet("ingresos")]
    [Authorize(Policy = "Permiso:reportes:leer")]
    public async Task<IActionResult> ReporteIngresos(
        [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, CancellationToken cancellationToken = default)
        => Ok(await _service.GetReporteIngresosAsync(desde, hasta, cancellationToken));

    [HttpGet("ingresos/csv")]
    [Authorize(Policy = "Permiso:reportes:exportar")]
    public async Task<IActionResult> ExportIngresosCsv(
        [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, CancellationToken cancellationToken = default)
    {
        var rows = await _service.GetReporteIngresosAsync(desde, hasta, cancellationToken);
        var csv = _service.BuildCsv(rows, new (string, Func<ReporteIngresoItemDto, object?>)[]
        {
            ("FolioRecibo", r => r.FolioRecibo),
            ("FechaPago", r => r.FechaPago),
            ("Cliente", r => r.Cliente),
            ("Orden", r => r.FolioOrden),
            ("TipoPago", r => r.TipoPago),
            ("Estatus", r => r.Estatus),
            ("Monto", r => r.Monto)
        });
        await LogExportAsync("reporte_ingresos", cancellationToken);
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(),
            "text/csv; charset=utf-8", $"reporte-ingresos-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet("inventario")]
    [Authorize(Policy = "Permiso:reportes:leer")]
    public async Task<IActionResult> ReporteInventario(
        [FromQuery] bool? soloStockBajo, CancellationToken cancellationToken = default)
        => Ok(await _service.GetReporteInventarioAsync(soloStockBajo, cancellationToken));

    [HttpGet("inventario/csv")]
    [Authorize(Policy = "Permiso:reportes:exportar")]
    public async Task<IActionResult> ExportInventarioCsv(
        [FromQuery] bool? soloStockBajo, CancellationToken cancellationToken = default)
    {
        var rows = await _service.GetReporteInventarioAsync(soloStockBajo, cancellationToken);
        var csv = _service.BuildCsv(rows, new (string, Func<ReporteInventarioItemDto, object?>)[]
        {
            ("SKU", r => r.Sku),
            ("Refaccion", r => r.NombreRefaccion),
            ("Categoria", r => r.Categoria),
            ("Disponible", r => r.ExistenciaDisponible),
            ("StockMinimo", r => r.StockMinimo),
            ("CostoPromedio", r => r.CostoPromedio),
            ("ValorInventario", r => r.ValorInventario),
            ("StockBajo", r => r.StockBajo)
        });
        await LogExportAsync("reporte_inventario", cancellationToken);
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(),
            "text/csv; charset=utf-8", $"reporte-inventario-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet("historial-vehiculo/{idVehiculo:int}")]
    [Authorize(Policy = "Permiso:reportes:leer")]
    public async Task<IActionResult> HistorialVehiculo(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetHistorialServicioVehiculoAsync(idVehiculo, cancellationToken);
        return dto is null ? NotFound(new { message = "Vehículo no encontrado." }) : Ok(dto);
    }

    private async Task LogExportAsync(string detalle, CancellationToken cancellationToken)
    {
        if (_currentUser.IdUsuario.HasValue)
        {
            await _audit.LogAccessAsync(_currentUser.IdUsuario.Value, _currentUser.IdSesion,
                "exportacion", "reportes", $"Exportación CSV: {detalle}", cancellationToken: cancellationToken);
        }
    }
}
