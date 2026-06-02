namespace OrderService.Common.Responses;

public class OrderItemsResponse
{
    public int OrderId { get; set; }
    public List<OrderItemResponse> Data { get; set; } = new();
    public decimal OrderTotalAmount { get; set; }
}
