using System.ComponentModel.DataAnnotations;

namespace OrderService.Common.Requests;

public class CreateOrderRequest
{
    [Required] public int CustomerId { get; set; }
    [Required] public string UserName { get; set; } = string.Empty;
    [Required] public string DeliveryAddress { get; set; } = string.Empty;
    [Required] public string ContactPhone { get; set; } = string.Empty;
    [Required, MinLength(1)] public List<CreateOrderItemRequest> Items { get; set; } = new();
}
