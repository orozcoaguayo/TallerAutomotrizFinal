namespace TallerAutomotriz.Application.Enums;

/// <summary>
/// Resultado de la creación inicial de la cuenta administradora.
/// </summary>
public enum AdminCreationResult
{
    Created,
    AlreadyExists,
    InvalidSetupToken,
    InvalidInput
}
