using Microsoft.EntityFrameworkCore;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;
using TallerAutomotriz.Application.Services;
using TallerAutomotriz.Domain.Entities;
using TallerAutomotriz.Infrastructure.Persistence;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Gestión de usuarios, roles, permisos, sesiones y consulta de bitácoras.
/// </summary>
public sealed class SeguridadService : ISeguridadService
{
    private const int MaxPageSize = 100;
    private readonly TallerAutomotrizDbContext _context;
    private readonly IAuditService _audit;

    public SeguridadService(TallerAutomotrizDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<PagedResult<UsuarioListDto>> ListUsuariosAsync(
        string? texto, bool? activo, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Usuarios
            .AsNoTracking()
            .Include(u => u.IdEmpleadoNavigation)
            .Include(u => u.UsuarioRolIdUsuarioNavigations)
                .ThenInclude(ur => ur.IdRolNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var term = texto.Trim().ToUpperInvariant();
            query = query.Where(u =>
                u.NombreUsuario.ToUpper().Contains(term) ||
                u.CorreoElectronico.ToUpper().Contains(term));
        }

        if (activo.HasValue)
            query = query.Where(u => u.Activo == activo.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(u => u.NombreUsuario)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<UsuarioListDto>
        {
            Items = items.Select(MapUsuario).ToList(),
            PageNumber = page,
            PageSize = size,
            TotalCount = total
        };
    }

    public async Task<UsuarioListDto?> GetUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var u = await _context.Usuarios
            .AsNoTracking()
            .Include(x => x.IdEmpleadoNavigation)
            .Include(x => x.UsuarioRolIdUsuarioNavigations)
                .ThenInclude(ur => ur.IdRolNavigation)
            .FirstOrDefaultAsync(x => x.IdUsuario == idUsuario, cancellationToken);

        return u is null ? null : MapUsuario(u);
    }

    public async Task<ServiceResult<UsuarioListDto>> CreateUsuarioAsync(
        UsuarioCreateRequest request, int idUsuarioAsigno, CancellationToken cancellationToken = default)
    {
        var validation = SeguridadValidator.ValidateCreateUsuario(request);
        if (!validation.IsValid)
            return ServiceResult<UsuarioListDto>.Invalid(validation);

        var username = request.NombreUsuario.Trim();
        var correo = request.CorreoElectronico.Trim();

        if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario.ToUpper() == username.ToUpperInvariant(), cancellationToken))
            return ServiceResult<UsuarioListDto>.Conflict("Ya existe un usuario con ese nombre de usuario.");

        if (await _context.Usuarios.AnyAsync(u => u.CorreoElectronico.ToUpper() == correo.ToUpperInvariant(), cancellationToken))
            return ServiceResult<UsuarioListDto>.Conflict("Ya existe un usuario con ese correo electrónico.");

        if (request.IdEmpleado.HasValue)
        {
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleado.Value, cancellationToken))
                return ServiceResult<UsuarioListDto>.Invalid("El empleado seleccionado no existe.");
            if (await _context.Usuarios.AnyAsync(u => u.IdEmpleado == request.IdEmpleado.Value, cancellationToken))
                return ServiceResult<UsuarioListDto>.Conflict("El empleado ya tiene una cuenta de usuario vinculada.");
        }

        var roleIds = request.RoleIds.Distinct().ToList();
        var validRoleCount = await _context.Roles.CountAsync(r => roleIds.Contains(r.IdRol) && r.Activo, cancellationToken);
        if (validRoleCount != roleIds.Count)
            return ServiceResult<UsuarioListDto>.Invalid("Uno o más roles seleccionados no existen o están inactivos.");

        var usuario = new Usuario
        {
            IdEmpleado = request.IdEmpleado,
            NombreUsuario = username,
            CorreoElectronico = correo,
            ContrasenaHash = PasswordHasher.Hash(request.Password),
            AlgoritmoHash = PasswordHasher.AlgorithmName,
            IntentosFallidos = 0,
            RequiereCambioClave = request.RequiereCambioClave,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        var asignador = idUsuarioAsigno > 0 ? idUsuarioAsigno : usuario.IdUsuario;
        foreach (var rid in roleIds)
        {
            _context.UsuarioRols.Add(new UsuarioRol
            {
                IdUsuario = usuario.IdUsuario,
                IdRol = rid,
                FechaAsignacion = DateTime.UtcNow,
                IdUsuarioAsigno = asignador
            });
        }
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("usuarios", usuario.IdUsuario.ToString(), "INSERT", null,
            new { usuario.NombreUsuario, usuario.CorreoElectronico, usuario.IdEmpleado, roleIds }, cancellationToken: cancellationToken);

        return ServiceResult<UsuarioListDto>.Ok((await GetUsuarioAsync(usuario.IdUsuario, cancellationToken))!);
    }

    public async Task<ServiceResult<UsuarioListDto>> UpdateUsuarioAsync(
        int idUsuario, UsuarioUpdateRequest request, int idUsuarioAsigno, CancellationToken cancellationToken = default)
    {
        var validation = SeguridadValidator.ValidateUpdateUsuario(request);
        if (!validation.IsValid)
            return ServiceResult<UsuarioListDto>.Invalid(validation);

        var usuario = await _context.Usuarios
            .Include(u => u.UsuarioRolIdUsuarioNavigations)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);

        if (usuario is null)
            return ServiceResult<UsuarioListDto>.NotFound("Usuario no encontrado.");

        var correo = request.CorreoElectronico.Trim();
        if (await _context.Usuarios.AnyAsync(u => u.IdUsuario != idUsuario && u.CorreoElectronico.ToUpper() == correo.ToUpperInvariant(), cancellationToken))
            return ServiceResult<UsuarioListDto>.Conflict("Otro usuario ya usa ese correo electrónico.");

        if (request.IdEmpleado.HasValue)
        {
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == request.IdEmpleado.Value, cancellationToken))
                return ServiceResult<UsuarioListDto>.Invalid("El empleado seleccionado no existe.");
            if (await _context.Usuarios.AnyAsync(u => u.IdUsuario != idUsuario && u.IdEmpleado == request.IdEmpleado.Value, cancellationToken))
                return ServiceResult<UsuarioListDto>.Conflict("El empleado ya está vinculado a otro usuario.");
        }

        var roleIds = request.RoleIds.Distinct().ToList();
        var validRoleCount = await _context.Roles.CountAsync(r => roleIds.Contains(r.IdRol) && r.Activo, cancellationToken);
        if (validRoleCount != roleIds.Count)
            return ServiceResult<UsuarioListDto>.Invalid("Uno o más roles no existen o están inactivos.");

        var antes = new { usuario.CorreoElectronico, usuario.IdEmpleado, usuario.RequiereCambioClave, Roles = usuario.UsuarioRolIdUsuarioNavigations.Select(x => x.IdRol).ToList() };

        usuario.CorreoElectronico = correo;
        usuario.IdEmpleado = request.IdEmpleado;
        usuario.RequiereCambioClave = request.RequiereCambioClave;

        var existingRoles = usuario.UsuarioRolIdUsuarioNavigations.ToList();
        foreach (var rem in existingRoles.Where(x => !roleIds.Contains(x.IdRol)))
            _context.UsuarioRols.Remove(rem);

        var existingIds = existingRoles.Select(x => x.IdRol).ToHashSet();
        var asignador = idUsuarioAsigno > 0 ? idUsuarioAsigno : usuario.IdUsuario;
        foreach (var addId in roleIds.Where(id => !existingIds.Contains(id)))
        {
            _context.UsuarioRols.Add(new UsuarioRol
            {
                IdUsuario = idUsuario,
                IdRol = addId,
                FechaAsignacion = DateTime.UtcNow,
                IdUsuarioAsigno = asignador
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("usuarios", idUsuario.ToString(), "UPDATE", antes,
            new { usuario.CorreoElectronico, usuario.IdEmpleado, usuario.RequiereCambioClave, Roles = roleIds }, cancellationToken: cancellationToken);

        return ServiceResult<UsuarioListDto>.Ok((await GetUsuarioAsync(idUsuario, cancellationToken))!);
    }

    public async Task<ServiceResult<bool>> SetUsuarioActivoAsync(
        int idUsuario, bool activo, CancellationToken cancellationToken = default)
    {
        var usuario = await _context.Usuarios.FindAsync(new object[] { idUsuario }, cancellationToken);
        if (usuario is null)
            return ServiceResult<bool>.NotFound("Usuario no encontrado.");

        var antes = new { usuario.Activo };
        usuario.Activo = activo;
        if (!activo)
        {
            // Revoca sesiones activas al desactivar la cuenta
            var sesiones = await _context.Sesiones
                .Where(s => s.IdUsuario == idUsuario && s.FechaCierre == null)
                .ToListAsync(cancellationToken);
            var ahora = DateTime.UtcNow;
            foreach (var s in sesiones)
            {
                s.FechaCierre = ahora;
                s.MotivoCierre = "bloqueo";
            }
        }
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("usuarios", idUsuario.ToString(), "UPDATE", antes, new { usuario.Activo }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> ResetPasswordAsync(
        int idUsuario, ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var validation = SeguridadValidator.ValidateResetPassword(request);
        if (!validation.IsValid)
            return ServiceResult<bool>.Invalid(validation);

        var usuario = await _context.Usuarios.FindAsync(new object[] { idUsuario }, cancellationToken);
        if (usuario is null)
            return ServiceResult<bool>.NotFound("Usuario no encontrado.");

        usuario.ContrasenaHash = PasswordHasher.Hash(request.NewPassword);
        usuario.AlgoritmoHash = PasswordHasher.AlgorithmName;
        usuario.RequiereCambioClave = request.RequiereCambioClave;
        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("usuarios", idUsuario.ToString(), "UPDATE", null,
            new { accion = "reset_password", request.RequiereCambioClave }, cancellationToken: cancellationToken);

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> UnlockUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var usuario = await _context.Usuarios.FindAsync(new object[] { idUsuario }, cancellationToken);
        if (usuario is null)
            return ServiceResult<bool>.NotFound("Usuario no encontrado.");

        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("usuarios", idUsuario.ToString(), "UPDATE", null,
            new { accion = "desbloqueo" }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<IReadOnlyList<RoleDto>> ListRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolPermisos)
                .ThenInclude(rp => rp.IdPermisoNavigation)
            .Include(r => r.UsuarioRols)
            .OrderBy(r => r.NombreRol)
            .ToListAsync(cancellationToken);

        return roles.Select(MapRole).ToList();
    }

    public async Task<RoleDto?> GetRoleAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolPermisos)
                .ThenInclude(rp => rp.IdPermisoNavigation)
            .Include(r => r.UsuarioRols)
            .FirstOrDefaultAsync(r => r.IdRol == idRol, cancellationToken);

        return role is null ? null : MapRole(role);
    }

    public async Task<ServiceResult<RoleDto>> CreateRoleAsync(RoleSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = SeguridadValidator.ValidateRole(request);
        if (!validation.IsValid)
            return ServiceResult<RoleDto>.Invalid(validation);

        var nombre = request.NombreRol.Trim();
        if (await _context.Roles.AnyAsync(r => r.NombreRol.ToUpper() == nombre.ToUpperInvariant(), cancellationToken))
            return ServiceResult<RoleDto>.Conflict("Ya existe un rol con ese nombre.");

        var permisoIds = request.PermisoIds.Distinct().ToList();
        if (permisoIds.Count > 0)
        {
            var count = await _context.Permisos.CountAsync(p => permisoIds.Contains(p.IdPermiso), cancellationToken);
            if (count != permisoIds.Count)
                return ServiceResult<RoleDto>.Invalid("Uno o más permisos seleccionados no existen.");
        }

        var role = new Role
        {
            NombreRol = nombre,
            Descripcion = request.Descripcion?.Trim() ?? string.Empty,
            EsSistema = false,
            Activo = true
        };
        _context.Roles.Add(role);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var pid in permisoIds)
        {
            _context.RolPermisos.Add(new RolPermiso
            {
                IdRol = role.IdRol,
                IdPermiso = pid,
                FechaAsignacion = DateTime.UtcNow
            });
        }
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("roles", role.IdRol.ToString(), "INSERT", null,
            new { role.NombreRol, role.Descripcion, permisoIds }, cancellationToken: cancellationToken);

        return ServiceResult<RoleDto>.Ok((await GetRoleAsync(role.IdRol, cancellationToken))!);
    }

    public async Task<ServiceResult<RoleDto>> UpdateRoleAsync(int idRol, RoleSaveRequest request, CancellationToken cancellationToken = default)
    {
        var validation = SeguridadValidator.ValidateRole(request);
        if (!validation.IsValid)
            return ServiceResult<RoleDto>.Invalid(validation);

        var role = await _context.Roles
            .Include(r => r.RolPermisos)
            .FirstOrDefaultAsync(r => r.IdRol == idRol, cancellationToken);

        if (role is null)
            return ServiceResult<RoleDto>.NotFound("Rol no encontrado.");

        var nombre = request.NombreRol.Trim();
        if (role.EsSistema && !string.Equals(role.NombreRol, nombre, StringComparison.OrdinalIgnoreCase))
            return ServiceResult<RoleDto>.Conflict("No se puede renombrar un rol de sistema.");

        if (await _context.Roles.AnyAsync(r => r.IdRol != idRol && r.NombreRol.ToUpper() == nombre.ToUpperInvariant(), cancellationToken))
            return ServiceResult<RoleDto>.Conflict("Otro rol ya tiene ese nombre.");

        var permisoIds = request.PermisoIds.Distinct().ToList();
        if (permisoIds.Count > 0)
        {
            var count = await _context.Permisos.CountAsync(p => permisoIds.Contains(p.IdPermiso), cancellationToken);
            if (count != permisoIds.Count)
                return ServiceResult<RoleDto>.Invalid("Uno o más permisos no existen.");
        }

        var antes = new { role.NombreRol, role.Descripcion, Permisos = role.RolPermisos.Select(x => x.IdPermiso).ToList() };

        role.NombreRol = nombre;
        role.Descripcion = request.Descripcion?.Trim() ?? string.Empty;

        var existing = role.RolPermisos.ToList();
        foreach (var rem in existing.Where(x => !permisoIds.Contains(x.IdPermiso)))
            _context.RolPermisos.Remove(rem);

        var existingIds = existing.Select(x => x.IdPermiso).ToHashSet();
        foreach (var addId in permisoIds.Where(id => !existingIds.Contains(id)))
        {
            _context.RolPermisos.Add(new RolPermiso
            {
                IdRol = idRol,
                IdPermiso = addId,
                FechaAsignacion = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("roles", idRol.ToString(), "UPDATE", antes,
            new { role.NombreRol, role.Descripcion, Permisos = permisoIds }, cancellationToken: cancellationToken);

        return ServiceResult<RoleDto>.Ok((await GetRoleAsync(idRol, cancellationToken))!);
    }

    public async Task<ServiceResult<bool>> SetRoleActivoAsync(int idRol, bool activo, CancellationToken cancellationToken = default)
    {
        var role = await _context.Roles.FindAsync(new object[] { idRol }, cancellationToken);
        if (role is null)
            return ServiceResult<bool>.NotFound("Rol no encontrado.");

        if (role.EsSistema && !activo)
            return ServiceResult<bool>.Conflict("No se puede desactivar un rol de sistema.");

        var antes = new { role.Activo };
        role.Activo = activo;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("roles", idRol.ToString(), "UPDATE", antes, new { role.Activo }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<IReadOnlyList<PermisoDto>> ListPermisosAsync(CancellationToken cancellationToken = default)
        => await _context.Permisos
            .AsNoTracking()
            .OrderBy(p => p.Modulo)
            .ThenBy(p => p.Accion)
            .Select(p => new PermisoDto
            {
                IdPermiso = p.IdPermiso,
                ClavePermiso = p.ClavePermiso,
                Modulo = p.Modulo,
                Accion = p.Accion,
                Descripcion = p.Descripcion
            })
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<BitacoraAccesoDto>> ListBitacoraAccesosAsync(
        string? evento, string? modulo, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.BitacoraAccesos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(evento))
            query = query.Where(b => b.Evento == evento.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(modulo))
            query = query.Where(b => b.ModuloAccedido.Contains(modulo.Trim()));
        if (idUsuario.HasValue)
            query = query.Where(b => b.IdUsuario == idUsuario.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(b => b.FechaEvento)
            .ThenByDescending(b => b.IdBitacoraAcceso)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(b => new BitacoraAccesoDto
            {
                IdBitacoraAcceso = b.IdBitacoraAcceso,
                IdUsuario = b.IdUsuario,
                NombreUsuario = b.IdUsuarioNavigation.NombreUsuario,
                IdSesion = b.IdSesion,
                Evento = b.Evento,
                ModuloAccedido = b.ModuloAccedido,
                DireccionIp = b.DireccionIp,
                FechaEvento = b.FechaEvento,
                Detalle = b.Detalle
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<BitacoraAccesoDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<PagedResult<BitacoraCambioDto>> ListBitacoraCambiosAsync(
        string? tabla, string? accion, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.BitacoraCambios.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(tabla))
            query = query.Where(b => b.TablaAfectada.Contains(tabla.Trim()));
        if (!string.IsNullOrWhiteSpace(accion))
            query = query.Where(b => b.Accion == accion.Trim().ToUpperInvariant());
        if (idUsuario.HasValue)
            query = query.Where(b => b.IdUsuario == idUsuario.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(b => b.FechaCambio)
            .ThenByDescending(b => b.IdBitacoraCambio)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(b => new BitacoraCambioDto
            {
                IdBitacoraCambio = b.IdBitacoraCambio,
                IdUsuario = b.IdUsuario,
                NombreUsuario = b.IdUsuarioNavigation.NombreUsuario,
                TablaAfectada = b.TablaAfectada,
                IdRegistro = b.IdRegistro,
                Accion = b.Accion,
                ValoresAnteriores = b.ValoresAnteriores,
                ValoresNuevos = b.ValoresNuevos,
                DireccionIp = b.DireccionIp,
                FechaCambio = b.FechaCambio
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<BitacoraCambioDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<PagedResult<IntentoAccesoDto>> ListIntentosAccesoAsync(
        string? resultado, string? usuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.IntentosAccesos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(resultado))
            query = query.Where(i => i.Resultado == resultado.Trim().ToLowerInvariant());
        if (!string.IsNullOrWhiteSpace(usuario))
            query = query.Where(i => i.NombreUsuarioIntentado.Contains(usuario.Trim()));

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(i => i.FechaIntento)
            .ThenByDescending(i => i.IdIntento)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(i => new IntentoAccesoDto
            {
                IdIntento = i.IdIntento,
                IdUsuario = i.IdUsuario,
                NombreUsuarioIntentado = i.NombreUsuarioIntentado,
                DireccionIp = i.DireccionIp,
                Resultado = i.Resultado,
                FechaIntento = i.FechaIntento
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<IntentoAccesoDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<PagedResult<SesionDto>> ListSesionesAsync(
        bool? soloActivas, int? idUsuario, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);
        var ahora = DateTime.UtcNow;

        var query = _context.Sesiones.AsNoTracking().AsQueryable();
        if (soloActivas == true)
            query = query.Where(s => s.FechaCierre == null && s.FechaExpiracion > ahora);
        if (idUsuario.HasValue)
            query = query.Where(s => s.IdUsuario == idUsuario.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(s => s.FechaInicio)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(s => new SesionDto
            {
                IdSesion = s.IdSesion,
                IdUsuario = s.IdUsuario,
                NombreUsuario = s.IdUsuarioNavigation.NombreUsuario,
                DireccionIp = s.DireccionIp,
                AgenteUsuario = s.AgenteUsuario,
                FechaInicio = s.FechaInicio,
                FechaExpiracion = s.FechaExpiracion,
                FechaCierre = s.FechaCierre,
                MotivoCierre = s.MotivoCierre,
                Activa = s.FechaCierre == null && s.FechaExpiracion > ahora
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<SesionDto> { Items = items, PageNumber = page, PageSize = size, TotalCount = total };
    }

    public async Task<ServiceResult<bool>> RevocarSesionAsync(long idSesion, CancellationToken cancellationToken = default)
    {
        var sesion = await _context.Sesiones.FindAsync(new object[] { idSesion }, cancellationToken);
        if (sesion is null)
            return ServiceResult<bool>.NotFound("Sesión no encontrada.");

        if (sesion.FechaCierre.HasValue)
            return ServiceResult<bool>.Conflict("La sesión ya está cerrada.");

        sesion.FechaCierre = DateTime.UtcNow;
        sesion.MotivoCierre = "revocada";
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogChangeAsync("sesiones", idSesion.ToString(), "UPDATE", null,
            new { motivo_cierre = "revocada" }, cancellationToken: cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    private static UsuarioListDto MapUsuario(Usuario u) => new()
    {
        IdUsuario = u.IdUsuario,
        IdEmpleado = u.IdEmpleado,
        NombreEmpleado = u.IdEmpleadoNavigation is null
            ? null
            : $"{u.IdEmpleadoNavigation.Nombre} {u.IdEmpleadoNavigation.ApellidoPaterno}".Trim(),
        NombreUsuario = u.NombreUsuario,
        CorreoElectronico = u.CorreoElectronico,
        IntentosFallidos = u.IntentosFallidos,
        BloqueadoHasta = u.BloqueadoHasta,
        RequiereCambioClave = u.RequiereCambioClave,
        UltimoAcceso = u.UltimoAcceso,
        Activo = u.Activo,
        FechaCreacion = u.FechaCreacion,
        Roles = u.UsuarioRolIdUsuarioNavigations.Select(ur => ur.IdRolNavigation.NombreRol).OrderBy(x => x).ToList(),
        RoleIds = u.UsuarioRolIdUsuarioNavigations.Select(ur => ur.IdRol).ToList()
    };

    private static RoleDto MapRole(Role r) => new()
    {
        IdRol = r.IdRol,
        NombreRol = r.NombreRol,
        Descripcion = r.Descripcion,
        EsSistema = r.EsSistema,
        Activo = r.Activo,
        TotalPermisos = r.RolPermisos.Count,
        TotalUsuarios = r.UsuarioRols.Count,
        PermisoIds = r.RolPermisos.Select(rp => rp.IdPermiso).ToList(),
        ClavesPermiso = r.RolPermisos.Select(rp => rp.IdPermisoNavigation.ClavePermiso).OrderBy(x => x).ToList()
    };
}
