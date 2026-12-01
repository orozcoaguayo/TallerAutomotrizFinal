using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/system/database")]
[Authorize(Policy = "AdminOnly")]
public sealed class DatabaseController : ControllerBase
{
    private readonly IDatabaseConfigurationService _configuration;
    private readonly IDatabaseConnectionService _connections;
    private readonly IDatabaseConnectionValidator _validator;

    public DatabaseController(
        IDatabaseConfigurationService configuration,
        IDatabaseConnectionService connections,
        IDatabaseConnectionValidator validator)
    {
        _configuration = configuration;
        _connections = connections;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _configuration.GetAsync());

    [HttpGet("status")]
    public async Task<IActionResult> Status() => Ok(await _connections.TestCurrentAsync());

    [HttpPost("test")]
    public async Task<IActionResult> Test([FromBody] DatabaseConnectionRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { message = "Datos de conexión inválidos.", errors = validation.Errors });

        return Ok(await _connections.TestAsync(request));
    }

    [HttpPut("save")]
    public async Task<IActionResult> Save([FromBody] DatabaseConnectionRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { message = "Datos de conexión inválidos.", errors = validation.Errors });

        try
        {
            var saved = await _configuration.SaveAsync(request);
            return Ok(new { message = "Configuración guardada y cifrada correctamente.", configuration = saved });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("restore")]
    public async Task<IActionResult> Restore()
    {
        var restored = await _configuration.RestorePreviousAsync();
        if (restored is null)
            return NotFound(new { message = "No hay una configuración anterior disponible." });

        return Ok(new { message = "Configuración anterior restaurada.", configuration = restored });
    }
}