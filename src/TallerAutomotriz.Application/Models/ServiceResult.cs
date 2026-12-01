namespace TallerAutomotriz.Application.Models;

/// <summary>
/// Estado de una operación de servicio, usado por los controladores para elegir el código HTTP.
/// </summary>
public enum ServiceStatus
{
    Ok,
    Invalid,
    NotFound,
    Conflict
}

/// <summary>
/// Envuelve el resultado de una operación de servicio sin exponer entidades de Entity Framework.
/// </summary>
public sealed class ServiceResult<T>
{
    public ServiceStatus Status { get; set; } = ServiceStatus.Ok;

    public T? Data { get; set; }

    public IReadOnlyList<string> Errors { get; set; } = Array.Empty<string>();

    public bool Success => Status == ServiceStatus.Ok;

    public static ServiceResult<T> Ok(T data) => new() { Status = ServiceStatus.Ok, Data = data };

    public static ServiceResult<T> Invalid(ValidationResult validation) =>
        new() { Status = ServiceStatus.Invalid, Errors = validation.Errors };

    public static ServiceResult<T> Invalid(string error) =>
        new() { Status = ServiceStatus.Invalid, Errors = new[] { error } };

    public static ServiceResult<T> NotFound(string message) =>
        new() { Status = ServiceStatus.NotFound, Errors = new[] { message } };

    public static ServiceResult<T> Conflict(string message) =>
        new() { Status = ServiceStatus.Conflict, Errors = new[] { message } };
}
