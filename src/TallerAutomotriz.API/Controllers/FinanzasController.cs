using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/finanzas")]
[Authorize]
public sealed class FinanzasController : ControllerBase
{
    private readonly IFinanzasService _service;

    public FinanzasController(IFinanzasService service) => _service = service;

    // --- Caja ---
    [HttpGet("cajas")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> ListCajas(CancellationToken cancellationToken = default)
        => Ok(await _service.ListCajasAsync(cancellationToken));

    [HttpGet("metodos-pago")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> ListMetodosPago(CancellationToken cancellationToken = default)
        => Ok(await _service.ListMetodosPagoAsync(cancellationToken));

    [HttpGet("caja/turnos")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> ListTurnos(
        [FromQuery] string? estatus, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListTurnosCajaAsync(estatus, pageNumber, pageSize, cancellationToken));

    [HttpPost("caja/turnos")]
    [Authorize(Policy = "Permiso:pagos:crear")]
    public async Task<IActionResult> OpenTurno([FromBody] TurnoCajaOpenRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.OpenTurnoCajaAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("caja/turnos/{id:int}/cerrar")]
    [Authorize(Policy = "Permiso:pagos:actualizar")]
    public async Task<IActionResult> CloseTurno(int id, [FromBody] TurnoCajaCloseRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CloseTurnoCajaAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpGet("caja/movimientos")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> ListMovimientosCaja(
        [FromQuery] int? idTurnoCaja, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListMovimientosCajaAsync(idTurnoCaja, pageNumber, pageSize, cancellationToken));

    [HttpPost("caja/movimientos")]
    [Authorize(Policy = "Permiso:pagos:crear")]
    public async Task<IActionResult> CreateMovimientoCaja([FromBody] MovimientoCajaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateMovimientoCajaAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    // --- Pagos ---
    [HttpGet("pagos")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> ListPagos(
        [FromQuery] string? texto, [FromQuery] int? idOrdenTrabajo, [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListPagosAsync(texto, idOrdenTrabajo, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("pagos/{id:int}")]
    [Authorize(Policy = "Permiso:pagos:leer")]
    public async Task<IActionResult> GetPago(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetPagoAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Pago no encontrado." }) : Ok(dto);
    }

    [HttpPost("pagos")]
    [Authorize(Policy = "Permiso:pagos:crear")]
    public async Task<IActionResult> CreatePago([FromBody] PagoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreatePagoAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("pagos/{id:int}/cancelar")]
    [Authorize(Policy = "Permiso:pagos:actualizar")]
    public async Task<IActionResult> CancelPago(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.CancelPagoAsync(id, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    // --- Facturación interna ---
    [HttpGet("facturas")]
    [Authorize(Policy = "Permiso:facturacion:leer")]
    public async Task<IActionResult> ListFacturas(
        [FromQuery] string? texto, [FromQuery] int? idOrdenTrabajo, [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListFacturasAsync(texto, idOrdenTrabajo, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("facturas/{id:int}")]
    [Authorize(Policy = "Permiso:facturacion:leer")]
    public async Task<IActionResult> GetFactura(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetFacturaAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Factura no encontrada." }) : Ok(dto);
    }

    [HttpPost("facturas")]
    [Authorize(Policy = "Permiso:facturacion:crear")]
    public async Task<IActionResult> CreateFactura([FromBody] FacturaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateFacturaAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("facturas/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:facturacion:actualizar")]
    public async Task<IActionResult> ChangeFacturaEstatus(int id, [FromBody] FacturaEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeFacturaEstatusAsync(id, request.Estatus, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
