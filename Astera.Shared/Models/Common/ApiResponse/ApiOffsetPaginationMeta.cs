namespace Astera.Shared.Models.Common.ApiResponse;

public sealed record ApiOffsetPaginationMeta(int Page, int RowsPerPage, long Count)
{
    public int TotalPages => RowsPerPage > 0 ? (int)MathF.Ceiling((float)Count / RowsPerPage) : 0;
}
