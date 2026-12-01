using TallerAutomotriz.Application.DTOs;

namespace TallerAutomotriz.Application.Interfaces;

public interface IDatabaseConnectionService
{
    Task<ConnectionTestResultDto> TestAsync(DatabaseConnectionRequest request, CancellationToken cancellationToken = default);

    Task<ConnectionTestResultDto> TestCurrentAsync(CancellationToken cancellationToken = default);
}