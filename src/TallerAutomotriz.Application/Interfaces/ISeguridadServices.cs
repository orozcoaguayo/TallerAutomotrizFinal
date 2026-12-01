using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Enums;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface ICurrentUserService
{
    int? IdUsuario { get; }
    long? IdSesion { get; }
    string Username { get; }
    string IpAddress { get; }
    string? UserAgent { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool HasPermission(string clavePermiso);
}

public interface IAuditService
{
    Task LogAccessAsync(int idUsuario, long? idSesion, string evento, string modulo, string? detalle = null, string? ipOverride = null, CancellationToken cancellationToken = default);
    Task LogChangeAsync(string tablaAfectada, string idRegistro, string accion, object? valoresAnteriores, object? valoresNuevos, int? idUsuarioOverride = null, CancellationToken cancellationToken = default);
}

public interface IAuthService
{
    Task<AdminCreationResult> CreateInitialAdminAsync(string setupToken, string username, string password, CancellationToken cancellationToken = default);
    Task<AuthLoginResult> LoginAsync(LoginRequest request, string ipAddress, string? userAgent, CancellationToken cancellationToken = default);
    Task LogoutAsync(int idUsuario, long? idSesion, string ipAddress, CancellationToken cancellationToken = default);
    Task<bool> IsSessionValidAsync(int idUsuario, long idSesion, string? tokenHash, CancellationToken cancellationToken = default);
    Task<AuthenticatedUserDto?> GetCurrentUserAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> ChangePasswordAsync(int idUsuario, ChangePasswordRequest request, string ipAddress, CancellationToken cancellationToken = default);
}

public interface ISeguridadService
{
    Task<PagedResult<UsuarioListDto>> ListUsuariosAsync(string? texto, bool? activo, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<UsuarioListDto?> GetUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<ServiceResult<UsuarioListDto>> CreateUsuarioAsync(UsuarioCreateRequest request, int idUsuarioAsigno, CancellationToken cancellationToken = default);
    Task<ServiceResult<UsuarioListDto>> UpdateUsuarioAsync(int idUsuario, UsuarioUpdateRequest request, int idUsuarioAsigno, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> SetUsuarioActivoAsync(int idUsuario, bool activo, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> ResetPasswordAsync(int idUsuario, ResetPasswordRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> UnlockUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleDto>> ListRolesAsync(CancellationToken cancellationToken = default);
    Task<RoleDto?> GetRoleAsync(int idRol, CancellationToken cancellationToken = default);
    Task<ServiceResult<RoleDto>> CreateRoleAsync(RoleSaveRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<RoleDto>> UpdateRoleAsync(int idRol, RoleSaveRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> SetRoleActivoAsync(int idRol, bool activo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PermisoDto>> ListPermisosAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<BitacoraAccesoDto>> ListBitacoraAccesosAsync(string? evento, string? modulo, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<BitacoraCambioDto>> ListBitacoraCambiosAsync(string? tabla, string? accion, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<IntentoAccesoDto>> ListIntentosAccesoAsync(string? resultado, string? usuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<SesionDto>> ListSesionesAsync(bool? soloActivas, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RevocarSesionAsync(long idSesion, CancellationToken cancellationToken = default);
}
