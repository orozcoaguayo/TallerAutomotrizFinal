using System.Security.Cryptography;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Generador de folios únicos con entropía criptográfica y verificación de unicidad.
/// </summary>
internal static class FolioHelper
{
    public static async Task<string> GenerarUnicoAsync(
        string prefijo,
        Func<string, CancellationToken, Task<bool>> existe,
        CancellationToken cancellationToken,
        int maxLength = 20)
    {
        for (var intento = 0; intento < 15; intento++)
        {
            var stamp = DateTime.UtcNow.ToString("yyMMddHHmm");
            var randomHex = Convert.ToHexString(RandomNumberGenerator.GetBytes(3)); // 6 hex chars
            var candidato = $"{prefijo}-{stamp}-{randomHex}";
            if (candidato.Length > maxLength)
                candidato = candidato[..maxLength];

            if (!await existe(candidato, cancellationToken))
                return candidato;
        }

        throw new InvalidOperationException("No fue posible generar un folio único.");
    }
}
