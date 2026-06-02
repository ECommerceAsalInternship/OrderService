namespace OrderService.Common.Responses;

public class CustomerOrdersResponse
{
    public int CustomerId { get; set; }
    public List<OrderSummaryResponse> Data { get; set; } = new();
}
