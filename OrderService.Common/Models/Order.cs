namespace OrderService.Common.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = "pending";

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
