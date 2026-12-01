using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/inventario")]
[Authorize]
public sealed class InventarioController : ControllerBase
{
    private readonly IInventarioService _service;

    public InventarioController(IInventarioService service) => _service = service;

    [HttpGet("refacciones")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> ListRefacciones(
        [FromQuery] string? texto,
        [FromQuery] bool? activo,
        [FromQuery] bool? soloStockBajo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListRefaccionesAsync(texto, activo, soloStockBajo, pageNumber, pageSize, cancellationToken));

    [HttpGet("refacciones/{id:int}")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> GetRefaccion(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetRefaccionAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Refacción no encontrada." }) : Ok(dto);
    }

    [HttpPost("refacciones")]
    [Authorize(Policy = "Permiso:inventario:crear")]
    public async Task<IActionResult> CreateRefaccion([FromBody] RefaccionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateRefaccionAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("refacciones/{id:int}")]
    [Authorize(Policy = "Permiso:inventario:actualizar")]
    public async Task<IActionResult> UpdateRefaccion(int id, [FromBody] RefaccionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateRefaccionAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("refacciones/{id:int}/activo")]
    [Authorize(Policy = "Permiso:inventario:actualizar")]
    public async Task<IActionResult> SetRefaccionActivo(int id, [FromBody] ActivoRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.SetRefaccionActivoAsync(id, request.Activo, cancellationToken);
        return result.Success ? Ok(new { message = "Estado de la refacción actualizado." }) : MapError(result);
    }

    [HttpGet("existencias")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> ListExistencias(
        [FromQuery] string? texto,
        [FromQuery] int? idAlmacen,
        [FromQuery] bool? soloStockBajo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListExistenciasAsync(texto, idAlmacen, soloStockBajo, pageNumber, pageSize, cancellationToken));

    [HttpGet("movimientos")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> ListMovimientos(
        [FromQuery] string? tipoMovimiento,
        [FromQuery] int? idOrdenTrabajo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListMovimientosAsync(tipoMovimiento, idOrdenTrabajo, pageNumber, pageSize, cancellationToken));

    [HttpPost("movimientos")]
    [Authorize(Policy = "Permiso:inventario:crear")]
    public async Task<IActionResult> CreateMovimiento([FromBody] MovimientoInventarioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateMovimientoAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpGet("catalogos/categorias")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> GetCategorias(CancellationToken cancellationToken = default)
        => Ok(await _service.GetCategoriasAsync(cancellationToken));

    [HttpGet("catalogos/almacenes")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> GetAlmacenes(CancellationToken cancellationToken = default)
        => Ok(await _service.GetAlmacenesAsync(cancellationToken));

    [HttpGet("catalogos/ubicaciones")]
    [Authorize(Policy = "Permiso:inventario:leer")]
    public async Task<IActionResult> GetUbicaciones([FromQuery] int? idAlmacen, CancellationToken cancellationToken = default)
        => Ok(await _service.GetUbicacionesAsync(idAlmacen, cancellationToken));

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
