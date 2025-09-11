using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Business.Services;
using OrderService.Domain;
using OrderService.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderAppService _orderService;

    public OrdersController(OrderAppService orderService)
    {
        _orderService = orderService;
    }

    // CREATE


    [HttpPost]
    [Authorize(Policy = "AdminOrClient")]
    // [SwaggerOperation(Summary = "Create a new order", Description = "Creates a new order in the system.")]
    //[SwaggerResponse(200, "Order created successfully", typeof(BaseResponse<object>))]
    public async Task<ActionResult<BaseResponse<object>>> Create([FromBody] Order order)
    {
        var id = await _orderService.CreateOrderAsync(order);

        return Ok(BaseResponse<object>.Success(
            new { orderId = id },
            "Order created successfully"
        ));
    }

    // GET ALL
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    // [SwaggerOperation(Summary = "Get all orders", Description = "Retrieves all active orders.")]
    //[SwaggerResponse(200, "Orders fetched successfully", typeof(BaseResponse<IEnumerable<Order>>))]
    public async Task<ActionResult<BaseResponse<IEnumerable<Order>>>> GetAll()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return Ok(BaseResponse<IEnumerable<Order>>.Success(
            orders,
            "Orders fetched successfully"
        ));
    }

    // GET BY ID
    [HttpGet("{id}")]
    [Authorize(Policy = "AdminOnly")]
    //[SwaggerOperation(Summary = "Get an order by ID", Description = "Retrieves a specific order by its ID.")]
    //[SwaggerResponse(200, "Order found", typeof(BaseResponse<Order>))]
    //[SwaggerResponse(404, "Order not found", typeof(BaseResponse<Order>))]
    public async Task<ActionResult<BaseResponse<Order>>> GetById(long id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound(BaseResponse<Order>.Fail("Order not found", 404));

        return Ok(BaseResponse<Order>.Success(order));
    }

    // UPDATE
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    // [SwaggerOperation(Summary = "Update an order", Description = "Updates an existing order.")]
    //[SwaggerResponse(200, "Order updated successfully", typeof(BaseResponse<object>))]
    //[SwaggerResponse(404, "Order not found", typeof(BaseResponse<object>))]
    public async Task<ActionResult<BaseResponse<object>>> Update(long id, [FromBody] Order order)
    {
        order.Id = id;
        var success = await _orderService.UpdateOrderAsync(order);

        if (!success)
            return NotFound(BaseResponse<object>.Fail("Order not found", 404));

        return Ok(BaseResponse<object>.Success(
            new { orderId = id },
            "Order updated successfully"
        ));
    }

    // DELETE
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    // [SwaggerOperation(Summary = "Delete an order", Description = "Soft deletes an existing order.")]
    //[SwaggerResponse(200, "Order deleted successfully", typeof(BaseResponse<object>))]
    ///[SwaggerResponse(404, "Order not found", typeof(BaseResponse<object>))]
    public async Task<ActionResult<BaseResponse<object>>> Delete(long id, [FromQuery] string updatedBy)
    {
        var success = await _orderService.DeleteOrderAsync(id, updatedBy);

        if (!success)
            return NotFound(BaseResponse<object>.Fail("Order not found", 404));

        return Ok(BaseResponse<object>.Success(
            new { orderId = id },
            "Order deleted successfully"
        ));
    }
}