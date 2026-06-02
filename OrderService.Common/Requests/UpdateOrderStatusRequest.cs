using System.ComponentModel.DataAnnotations;

namespace OrderService.Common.Requests;

public class UpdateOrderStatusRequest
{
    [Required] public string Status { get; set; } = string.Empty;
}
