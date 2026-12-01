namespace TallerAutomotriz.Application.Models;

public sealed class ValidationResult
{
    private readonly List<string> _errors = new();

    public IReadOnlyList<string> Errors => _errors;

    public bool IsValid => _errors.Count == 0;

    public void AddError(string error) => _errors.Add(error);

    public static ValidationResult Ok() => new();
}