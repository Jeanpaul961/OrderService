using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Business.Services;
using OrderService.Domain;
using OrderService.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController : ControllerBase
{
    private readonly OrderItemAppService _service;

    public OrderItemsController(OrderItemAppService service) => _service = service;

    [HttpPost]
    [Authorize(Policy = "AdminOrClient")]
    //[SwaggerOperation(Summary = "Add an item to an order")]
    public async Task<ActionResult<BaseResponse<object>>> Create([FromBody] OrderItem item)
    {
        var id = await _service.CreateOrderItemAsync(item);
        return Ok(BaseResponse<object>.Success(new { itemId = id }, "Order item created successfully"));
    }

    [HttpGet("{orderId}")]
    [Authorize(Policy = "AdminOnly")]
    //[SwaggerOperation(Summary = "Get items for an order")]
    public async Task<ActionResult<BaseResponse<IEnumerable<OrderItem>>>> GetByOrderId(long orderId)
    {
        var items = await _service.GetItemsByOrderIdAsync(orderId);
        return Ok(BaseResponse<IEnumerable<OrderItem>>.Success(items, "Order items fetched successfully"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    // [SwaggerOperation(Summary = "Update an order item")]
    public async Task<ActionResult<BaseResponse<object>>> Update(long id, [FromBody] OrderItem item)
    {
        item.Id = id;
        var success = await _service.UpdateOrderItemAsync(item);
        if (!success)
            return NotFound(BaseResponse<object>.Fail("Order item not found", 404));

        return Ok(BaseResponse<object>.Success(new { itemId = id }, "Order item updated successfully"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    //[SwaggerOperation(Summary = "Delete an order item (soft delete)")]
    public async Task<ActionResult<BaseResponse<object>>> Delete(long id, [FromQuery] string updatedBy)
    {
        var success = await _service.DeleteOrderItemAsync(id, updatedBy);
        if (!success)
            return NotFound(BaseResponse<object>.Fail("Order item not found", 404));

        return Ok(BaseResponse<object>.Success(new { itemId = id }, "Order item deleted successfully"));
    }
}
