using Microsoft.EntityFrameworkCore;
using OrderService.Common.Models;
using OrderService.DAL.Interfaces;

namespace OrderService.DAL;

public class OrderRepository(OrderDbContext db) : IOrderRepository
{
    private static readonly HashSet<string> TerminalStatuses = ["shipped", "delivered", "cancelled"];

    public async Task<(List<Order> Items, int Total)> GetAllAsync(int page, int limit, string? status)
    {
        var query = db.Orders.Include(o => o.Items).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.OrderStatus == status);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Order?> GetByIdAsync(int id) =>
        await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<Order>> GetByCustomerIdAsync(int customerId) =>
        await db.Orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<Order> CreateAsync(Order order)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> UpdateStatusAsync(int id, string status)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return null;

        order.OrderStatus = status;
        await db.SaveChangesAsync();
        return order;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null) return false;

        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<List<OrderItem>> GetItemsByOrderIdAsync(int orderId) =>
        await db.OrderItems.Where(i => i.OrderId == orderId).ToListAsync();

    public async Task<OrderItem?> GetItemByIdAsync(int orderId, int itemId) =>
        await db.OrderItems.FirstOrDefaultAsync(i => i.OrderId == orderId && i.Id == itemId);
}
