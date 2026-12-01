namespace TallerAutomotriz.Application.DTOs;

public sealed class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class ResetPasswordRequest
{
    public string NewPassword { get; set; } = string.Empty;
    public bool RequiereCambioClave { get; set; } = true;
}

public sealed class UsuarioListDto
{
    public int IdUsuario { get; set; }
    public int? IdEmpleado { get; set; }
    public string? NombreEmpleado { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public short IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public bool RequiereCambioClave { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
    public IReadOnlyList<int> RoleIds { get; set; } = Array.Empty<int>();
}

public sealed class UsuarioCreateRequest
{
    public int? IdEmpleado { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RequiereCambioClave { get; set; } = true;
    public List<int> RoleIds { get; set; } = new();
}

public sealed class UsuarioUpdateRequest
{
    public int? IdEmpleado { get; set; }
    public string CorreoElectronico { get; set; } = string.Empty;
    public bool RequiereCambioClave { get; set; }
    public List<int> RoleIds { get; set; } = new();
}

public sealed class RoleDto
{
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsSistema { get; set; }
    public bool Activo { get; set; }
    public int TotalPermisos { get; set; }
    public int TotalUsuarios { get; set; }
    public IReadOnlyList<int> PermisoIds { get; set; } = Array.Empty<int>();
    public IReadOnlyList<string> ClavesPermiso { get; set; } = Array.Empty<string>();
}

public sealed class RoleSaveRequest
{
    public string NombreRol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public List<int> PermisoIds { get; set; } = new();
}

public sealed class PermisoDto
{
    public int IdPermiso { get; set; }
    public string ClavePermiso { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public sealed class BitacoraAccesoDto
{
    public long IdBitacoraAcceso { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public long? IdSesion { get; set; }
    public string Evento { get; set; } = string.Empty;
    public string ModuloAccedido { get; set; } = string.Empty;
    public string DireccionIp { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public string? Detalle { get; set; }
}

public sealed class BitacoraCambioDto
{
    public long IdBitacoraCambio { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string TablaAfectada { get; set; } = string.Empty;
    public string IdRegistro { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? ValoresAnteriores { get; set; }
    public string? ValoresNuevos { get; set; }
    public string? DireccionIp { get; set; }
    public DateTime FechaCambio { get; set; }
}

public sealed class IntentoAccesoDto
{
    public long IdIntento { get; set; }
    public int? IdUsuario { get; set; }
    public string NombreUsuarioIntentado { get; set; } = string.Empty;
    public string DireccionIp { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty;
    public DateTime FechaIntento { get; set; }
}

public sealed class SesionDto
{
    public long IdSesion { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string DireccionIp { get; set; } = string.Empty;
    public string? AgenteUsuario { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public DateTime? FechaCierre { get; set; }
    public string? MotivoCierre { get; set; }
    public bool Activa { get; set; }
}

public sealed class AuthLoginResult
{
    public bool Success { get; set; }
    public bool IsLocked { get; set; }
    public string? ErrorMessage { get; set; }
    public AuthenticatedUserDto? User { get; set; }
    public long? IdSesion { get; set; }
    public string? SessionTokenHash { get; set; }
}
