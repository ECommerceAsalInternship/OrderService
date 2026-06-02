namespace OrderService.Common.Responses;

public class UpdateOrderStatusResponse
{
    public int Id { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
