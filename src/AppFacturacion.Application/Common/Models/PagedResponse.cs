namespace AppFacturacion.Application.Common.Models;

public sealed record PagedResponse<TItem>(
    IReadOnlyCollection<TItem> Items,
    int PageNumber,
    int PageSize,
    int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
