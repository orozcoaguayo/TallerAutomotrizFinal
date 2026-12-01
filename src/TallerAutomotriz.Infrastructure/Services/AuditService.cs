using System.Text.Json;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Registro real en bitacora_acceso y bitacora_cambios.
/// </summary>
public sealed class AuditService : IAuditService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly TallerAutomotrizDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public AuditService(TallerAutomotrizDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task LogAccessAsync(
        int idUsuario,
        long? idSesion,
        string evento,
        string modulo,
        string? detalle = null,
        string? ipOverride = null,
        CancellationToken cancellationToken = default)
    {
        if (idUsuario <= 0) return;

        var ip = string.IsNullOrWhiteSpace(ipOverride) ? _currentUser.IpAddress : ipOverride.Trim();
        if (ip.Length > 45) ip = ip[..45];

        var mod = string.IsNullOrWhiteSpace(modulo) ? "sistema" : modulo.Trim();
        if (mod.Length > 40) mod = mod[..40];

        var det = detalle?.Trim();
        if (det is { Length: > 250 }) det = det[..250];

        _context.BitacoraAccesos.Add(new BitacoraAcceso
        {
            IdUsuario = idUsuario,
            IdSesion = idSesion,
            Evento = evento,
            ModuloAccedido = mod,
            DireccionIp = ip,
            FechaEvento = DateTime.UtcNow,
            Detalle = det
        });

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task LogChangeAsync(
        string tablaAfectada,
        string idRegistro,
        string accion,
        object? valoresAnteriores,
        object? valoresNuevos,
        int? idUsuarioOverride = null,
        CancellationToken cancellationToken = default)
    {
        var idUsuario = idUsuarioOverride ?? _currentUser.IdUsuario;
        if (!idUsuario.HasValue || idUsuario.Value <= 0) return;

        var tabla = tablaAfectada.Trim();
        if (tabla.Length > 64) tabla = tabla[..64];

        var reg = idRegistro.Trim();
        if (reg.Length > 40) reg = reg[..40];

        var act = accion.Trim().ToUpperInvariant();
        if (act is not ("INSERT" or "UPDATE" or "DELETE")) act = "UPDATE";

        var ip = _currentUser.IpAddress;
        if (ip.Length > 45) ip = ip[..45];

        _context.BitacoraCambios.Add(new BitacoraCambio
        {
            IdUsuario = idUsuario.Value,
            TablaAfectada = tabla,
            IdRegistro = reg,
            Accion = act,
            ValoresAnteriores = Serialize(valoresAnteriores),
            ValoresNuevos = Serialize(valoresNuevos),
            DireccionIp = ip,
            FechaCambio = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string? Serialize(object? value)
    {
        if (value is null) return null;
        if (value is string s) return s;
        return JsonSerializer.Serialize(value, JsonOptions);
    }
}
