namespace OrderService.Common.Responses;

public class PaginatedResponse<T>
{
    public List<T> Data { get; set; } = new();
    public PaginationMeta Pagination { get; set; } = new();
}
