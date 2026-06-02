using Microsoft.AspNetCore.Mvc;
using OrderService.BLL.Interfaces;
using OrderService.Common.Requests;
using OrderService.Common.Responses;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/v1")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    // GET /api/v1/orders
    [HttpGet("orders")]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10)
    {
        var (items, total) = await orderService.GetAllAsync(page, limit, status);
        return Ok(new
        {
            data = items,
            pagination = new { page, limit, total }
        });
    }

    // GET /api/v1/orders/{id}
    [HttpGet("orders/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await orderService.GetByIdAsync(id);
        if (order is null) return NotFound(new ErrorResponse { Error = "Order not found" });
        return Ok(order);
    }

    // GET /api/v1/customers/{id}/orders
    [HttpGet("customers/{id:int}/orders")]
    public async Task<IActionResult> GetByCustomerId(int id)
    {
        var orders = await orderService.GetByCustomerIdAsync(id);
        return Ok(new { customerId = id, data = orders });
    }

    // POST /api/v1/orders
    [HttpPost("orders")]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var order = await orderService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // PATCH /api/v1/orders/{id}/status
    [HttpPatch("orders/{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var (order, conflictReason) = await orderService.UpdateStatusAsync(id, request.Status);

        if (order is null && conflictReason is null)
            return NotFound(new ErrorResponse { Error = "Order not found" });

        if (conflictReason is not null)
            return Conflict(new
            {
                error = "Order status transition not allowed",
                message = conflictReason
            });

        return Ok(new UpdateOrderStatusResponse
        {
            Id = order!.Id,
            OrderStatus = order.OrderStatus,
            Message = $"Order {request.Status} successfully"
        });
    }

    // DELETE /api/v1/orders/{id}
    [HttpDelete("orders/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await orderService.DeleteAsync(id);
        if (!deleted) return NotFound(new ErrorResponse { Error = "Order not found" });

        return Ok(new DeleteOrderResponse { Id = id, Message = "Order record permanently deleted" });
    }

    // GET /api/v1/orders/{id}/items
    [HttpGet("orders/{id:int}/items")]
    public async Task<IActionResult> GetItems(int id)
    {
        var result = await orderService.GetItemsByOrderIdAsync(id);
        if (result is null) return NotFound(new ErrorResponse { Error = "Order not found" });

        var (items, total) = result.Value;
        return Ok(new OrderItemsResponse
        {
            OrderId = id,
            Data = items.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList(),
            OrderTotalAmount = total
        });
    }

    // GET /api/v1/orders/{id}/items/{itemId}
    [HttpGet("orders/{id:int}/items/{itemId:int}")]
    public async Task<IActionResult> GetItem(int id, int itemId)
    {
        var item = await orderService.GetItemByIdAsync(id, itemId);
        if (item is null) return NotFound(new ErrorResponse { Error = "Order item not found" });
        return Ok(item);
    }

    // POST /api/v1/orders/batch/query
    [HttpPost("orders/batch/query")]
    public async Task<IActionResult> BatchQuery([FromBody] BatchQueryRequest request)
    {
        if (request.Ids is null || request.Ids.Count == 0)
            return BadRequest(new { error = "Validation failed", details = new { ids = "IDs list cannot be empty" } });

        var tasks = request.Ids.Select(id => orderService.GetByIdAsync(id));
        var results = await Task.WhenAll(tasks);

        var found = results.Where(o => o is not null).ToList();
        var notFound = request.Ids
            .Zip(results, (id, order) => (id, order))
            .Where(x => x.order is null)
            .Select(x => x.id)
            .ToList();

        return Ok(new
        {
            data = found,
            requested = request.Ids.Count,
            found = found.Count,
            notFound
        });
    }
}

public class BatchQueryRequest
{
    public List<int> Ids { get; set; } = new();
}
