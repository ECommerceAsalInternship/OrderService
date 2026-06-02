using System.ComponentModel.DataAnnotations;

namespace OrderService.Common.Requests;

public class CreateOrderItemRequest
{
    [Required] public int ProductId { get; set; }
    [Required] public string ProductName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Range(0.01, double.MaxValue)] public decimal UnitPrice { get; set; }
}
