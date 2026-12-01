using System.Text.RegularExpressions;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

public static partial class SeguridadValidator
{
    public static ValidationResult ValidateCreateUsuario(UsuarioCreateRequest request)
    {
        var result = ValidationResult.Ok();

        if (string.IsNullOrWhiteSpace(request.NombreUsuario))
            result.AddError("NombreUsuario es obligatorio.");
        else
        {
            var u = request.NombreUsuario.Trim();
            if (u.Length < 3 || u.Length > 50)
                result.AddError("NombreUsuario debe tener entre 3 y 50 caracteres.");
            if (!UsernamePattern().IsMatch(u))
                result.AddError("NombreUsuario solo permite letras, números, punto, guion y guion bajo.");
        }

        ValidateEmail(request.CorreoElectronico, result);
        ValidatePassword(request.Password, result, "Password");

        if (request.RoleIds is null || request.RoleIds.Count == 0)
            result.AddError("Debe asignar al menos un rol al usuario.");

        return result;
    }

    public static ValidationResult ValidateUpdateUsuario(UsuarioUpdateRequest request)
    {
        var result = ValidationResult.Ok();
        ValidateEmail(request.CorreoElectronico, result);
        if (request.RoleIds is null || request.RoleIds.Count == 0)
            result.AddError("Debe asignar al menos un rol al usuario.");
        return result;
    }

    public static ValidationResult ValidateChangePassword(ChangePasswordRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            result.AddError("La contraseña actual es obligatoria.");
        ValidatePassword(request.NewPassword, result, "NewPassword");
        if (!string.IsNullOrEmpty(request.CurrentPassword) && request.CurrentPassword == request.NewPassword)
            result.AddError("La nueva contraseña debe ser diferente a la actual.");
        return result;
    }

    public static ValidationResult ValidateResetPassword(ResetPasswordRequest request)
    {
        var result = ValidationResult.Ok();
        ValidatePassword(request.NewPassword, result, "NewPassword");
        return result;
    }

    public static ValidationResult ValidateRole(RoleSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.NombreRol))
            result.AddError("NombreRol es obligatorio.");
        else if (request.NombreRol.Trim().Length is < 2 or > 40)
            result.AddError("NombreRol debe tener entre 2 y 40 caracteres.");

        if (request.Descripcion is { Length: > 200 })
            result.AddError("Descripcion no puede superar 200 caracteres.");

        return result;
    }

    private static void ValidateEmail(string? email, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(email))
            result.AddError("CorreoElectronico es obligatorio.");
        else if (email.Trim().Length > 150 || !EmailPattern().IsMatch(email.Trim()))
            result.AddError("CorreoElectronico no tiene un formato válido.");
    }

    private static void ValidatePassword(string? password, ValidationResult result, string field)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            result.AddError($"{field} debe tener al menos 8 caracteres.");
        else if (password.Length > 128)
            result.AddError($"{field} no puede superar 128 caracteres.");
    }

    [GeneratedRegex(@"^[A-Za-z0-9._-]+$")]
    private static partial Regex UsernamePattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();
}
