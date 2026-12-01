using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Gestión de vehículos, propietarios históricos, kilometraje y documentos.
/// El propietario actual se deriva de historial_propietarios; no existe en vehiculos.
/// </summary>
[ApiController]
[Route("api/vehiculos")]
[Authorize]
public sealed class VehiculosController : ControllerBase
{
    private readonly IVehiculoService _service;
    private readonly ICurrentUserService _currentUser;

    public VehiculosController(IVehiculoService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    /// <summary>Lista paginada de vehículos con filtros opcionales.</summary>
    [HttpGet]
    [Authorize(Policy = "Permiso:vehiculos:leer")]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] bool? activo,
        [FromQuery] int? idModelo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, activo, idModelo, pageNumber, pageSize, cancellationToken));

    /// <summary>Detalle con propietario vigente, último kilometraje y documentos.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Vehículo no encontrado." })
            : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] VehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int id, [FromBody] VehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/activo")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> SetActivo(
        int id, [FromBody] ActivoRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.SetActivoAsync(id, request.Activo, cancellationToken);
        return result.Success ? Ok(new { message = "Estado actualizado." }) : MapError(result);
    }

    /// <summary>Cambia el propietario cerrando la fila vigente e insertando otra.</summary>
    [HttpPost("{id:int}/propietarios")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CambiarPropietario(
        int id, [FromBody] CambioPropietarioRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CambiarPropietarioAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpGet("{id:int}/propietarios")]
    public async Task<IActionResult> GetHistorialPropietarios(
        int id, CancellationToken cancellationToken = default)
        => Ok(await _service.GetHistorialPropietariosAsync(id, cancellationToken));

    [HttpPost("{id:int}/kilometraje")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RegistrarKilometraje(
        int id, [FromBody] KilometrajeSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.RegistrarKilometrajeAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpGet("{id:int}/kilometraje")]
    public async Task<IActionResult> GetHistorialKilometraje(
        int id, CancellationToken cancellationToken = default)
        => Ok(await _service.GetHistorialKilometrajeAsync(id, cancellationToken));

    [HttpPost("{id:int}/documentos")]
    [Authorize(Policy = "Permiso:vehiculos:actualizar")]
    public async Task<IActionResult> CreateDocumento(
        int id, [FromBody] DocumentoVehiculoSaveRequest request, CancellationToken cancellationToken = default)
    {
        if (_currentUser.IdUsuario is > 0)
            request.IdUsuarioRegistro = _currentUser.IdUsuario.Value;

        var result = await _service.CreateDocumentoAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/documentos/{documentoId:int}")]
    [Authorize(Policy = "Permiso:vehiculos:eliminar")]
    public async Task<IActionResult> DeleteDocumento(
        int id, int documentoId, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteDocumentoAsync(id, documentoId, cancellationToken);
        return result.Success ? Ok(new { message = "Documento eliminado." }) : MapError(result);
    }

    /// <summary>Catálogos necesarios para los formularios (no se exponen entidades EF).</summary>
    [HttpGet("catalogos/marcas")]
    public async Task<IActionResult> GetMarcas(CancellationToken cancellationToken = default)
        => Ok(await _service.GetMarcasAsync(cancellationToken));

    [HttpGet("catalogos/tipos")]
    public async Task<IActionResult> GetTipos(CancellationToken cancellationToken = default)
        => Ok(await _service.GetTiposAsync(cancellationToken));

    [HttpGet("catalogos/modelos")]
    public async Task<IActionResult> GetModelos(
        [FromQuery] int? idMarca, CancellationToken cancellationToken = default)
        => Ok(await _service.GetModelosAsync(idMarca, cancellationToken));

    /// <summary>Usuarios activos que pueden registrar documentos (FK obligatoria).</summary>
    [HttpGet("catalogos/usuarios-registro")]
    public async Task<IActionResult> GetUsuariosRegistro(CancellationToken cancellationToken = default)
        => Ok(await _service.GetUsuariosRegistroAsync(cancellationToken));

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
