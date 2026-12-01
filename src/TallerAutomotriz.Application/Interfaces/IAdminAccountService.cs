using TallerAutomotriz.Application.Enums;

namespace TallerAutomotriz.Application.Interfaces;

public interface IAdminAccountService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(CancellationToken cancellationToken = default);

    Task<AdminCreationResult> CreateAsync(string setupToken, string username, string password, CancellationToken cancellationToken = default);

    Task<bool> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default);
}