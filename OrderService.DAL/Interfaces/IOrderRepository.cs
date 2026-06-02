using OrderService.Common.Models;

namespace OrderService.DAL.Interfaces;

public interface IOrderRepository
{
    Task<(List<Order> Items, int Total)> GetAllAsync(int page, int limit, string? status);
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetByCustomerIdAsync(int customerId);
    Task<Order> CreateAsync(Order order);
    Task<Order?> UpdateStatusAsync(int id, string status);
    Task<bool> DeleteAsync(int id);
    Task<List<OrderItem>> GetItemsByOrderIdAsync(int orderId);
    Task<OrderItem?> GetItemByIdAsync(int orderId, int itemId);
}
