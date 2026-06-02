using OrderService.BLL.Interfaces;
using OrderService.Common.DTOs;
using OrderService.Common.Models;
using OrderService.Common.Requests;
using OrderService.DAL.Interfaces;

namespace OrderService.BLL;

public class OrderService(IOrderRepository repository) : IOrderService
{
    // Valid status transitions: pending → confirmed → shipped → delivered | pending/confirmed → cancelled
    private static readonly Dictionary<string, HashSet<string>> AllowedTransitions = new()
    {
        ["pending"]   = ["confirmed", "cancelled"],
        ["confirmed"] = ["shipped", "cancelled"],
        ["shipped"]   = ["delivered"],
        ["delivered"] = [],
        ["cancelled"] = []
    };

    public async Task<(List<OrderDto> Items, int Total)> GetAllAsync(int page, int limit, string? status)
    {
        var (orders, total) = await repository.GetAllAsync(page, limit, status);
        return (orders.Select(MapToDto).ToList(), total);
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await repository.GetByIdAsync(id);
        return order is null ? null : MapToDto(order);
    }

    public async Task<List<OrderSummaryDto>> GetByCustomerIdAsync(int customerId)
    {
        var orders = await repository.GetByCustomerIdAsync(customerId);
        return orders.Select(o => new OrderSummaryDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            OrderStatus = o.OrderStatus
        }).ToList();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            UserName = request.UserName,
            DeliveryAddress = request.DeliveryAddress,
            ContactPhone = request.ContactPhone,
            OrderDate = DateTime.UtcNow,
            OrderStatus = "pending",
            Items = request.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.Quantity * i.UnitPrice
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(i => i.TotalPrice);

        var created = await repository.CreateAsync(order);
        return MapToDto(created);
    }

    public async Task<(OrderDto? Order, string? ConflictReason)> UpdateStatusAsync(int id, string status)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return (null, null);

        if (!AllowedTransitions.TryGetValue(existing.OrderStatus, out var allowed) || !allowed.Contains(status))
            return (null, $"Cannot transition from '{existing.OrderStatus}' to '{status}'");

        var updated = await repository.UpdateStatusAsync(id, status);
        return (updated is null ? null : MapToDto(updated), null);
    }

    public async Task<bool> DeleteAsync(int id) =>
        await repository.DeleteAsync(id);

    public async Task<(List<OrderItemDto> Items, decimal Total)?> GetItemsByOrderIdAsync(int orderId)
    {
        var order = await repository.GetByIdAsync(orderId);
        if (order is null) return null;

        var items = order.Items.Select(MapItemToDto).ToList();
        return (items, order.TotalAmount);
    }

    public async Task<OrderItemDto?> GetItemByIdAsync(int orderId, int itemId)
    {
        var item = await repository.GetItemByIdAsync(orderId, itemId);
        return item is null ? null : MapItemToDto(item);
    }

    // --- Mappers ---

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        CustomerId = o.CustomerId,
        UserName = o.UserName,
        OrderDate = o.OrderDate,
        TotalAmount = o.TotalAmount,
        DeliveryAddress = o.DeliveryAddress,
        ContactPhone = o.ContactPhone,
        OrderStatus = o.OrderStatus,
        Items = o.Items.Select(MapItemToDto).ToList()
    };

    private static OrderItemDto MapItemToDto(OrderItem i) => new()
    {
        Id = i.Id,
        ProductId = i.ProductId,
        ProductName = i.ProductName,
        Quantity = i.Quantity,
        UnitPrice = i.UnitPrice,
        TotalPrice = i.TotalPrice
    };
}
