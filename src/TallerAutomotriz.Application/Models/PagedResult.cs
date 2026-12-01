namespace TallerAutomotriz.Application.Models;

/// <summary>
/// Resultado paginado genérico. Evita devolver colecciones completas de la base de datos.
/// </summary>
/// <typeparam name="T">Tipo de elemento devuelto.</typeparam>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public int TotalCount { get; set; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
