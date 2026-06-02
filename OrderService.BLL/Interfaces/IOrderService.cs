using OrderService.Common.DTOs;
using OrderService.Common.Requests;

namespace OrderService.BLL.Interfaces;

public interface IOrderService
{
    Task<(List<OrderDto> Items, int Total)> GetAllAsync(int page, int limit, string? status);
    Task<OrderDto?> GetByIdAsync(int id);
    Task<List<OrderSummaryDto>> GetByCustomerIdAsync(int customerId);
    Task<OrderDto> CreateAsync(CreateOrderRequest request);
    Task<(OrderDto? Order, string? ConflictReason)> UpdateStatusAsync(int id, string status);
    Task<bool> DeleteAsync(int id);
    Task<(List<OrderItemDto> Items, decimal Total)?> GetItemsByOrderIdAsync(int orderId);
    Task<OrderItemDto?> GetItemByIdAsync(int orderId, int itemId);
}
