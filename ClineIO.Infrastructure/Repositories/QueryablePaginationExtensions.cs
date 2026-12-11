namespace ClineIO.Infrastructure.Repositories;

public static class QueryablePaginationExtensions
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    /// <summary>
    /// Aplica Skip/Take com valores seguros: página mínima 1, tamanho padrão 10 e máximo 100.
    /// </summary>
    public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int? page, int? pageSize)
    {
        var currentPage = page is > 0 ? page.Value : 1;
        var size = pageSize is > 0 ? Math.Min(pageSize.Value, MaxPageSize) : DefaultPageSize;
        return query.Skip((currentPage - 1) * size).Take(size);
    }
}
