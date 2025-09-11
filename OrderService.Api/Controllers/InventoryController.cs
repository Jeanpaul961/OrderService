using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Business.Services;
using OrderService.Domain;
using OrderService.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrClient")]
public class InventoryController : ControllerBase
{
    private readonly InventoryAppService _svc;
    public InventoryController(InventoryAppService svc) => _svc = svc;

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Create inventory item")]
    public async Task<ActionResult<BaseResponse<object>>> Create([FromBody] InventoryItem item)
    {
        var id = await _svc.CreateAsync(item);
        return Ok(BaseResponse<object>.Success(new { id }, "Item created"));
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Get all inventory items")]
    public async Task<ActionResult<BaseResponse<IEnumerable<InventoryItem>>>> GetAll()
    {
        var data = await _svc.GetAllAsync();
        return Ok(BaseResponse<IEnumerable<InventoryItem>>.Success(data, "Items fetched"));
    }

    [HttpGet("{id:long}")]
    [SwaggerOperation(Summary = "Get item by id")]
    public async Task<ActionResult<BaseResponse<InventoryItem>>> Get(long id)
    {
        var item = await _svc.GetByIdAsync(id);
        if (item == null) return NotFound(BaseResponse<InventoryItem>.Fail("Item not found", 404));
        return Ok(BaseResponse<InventoryItem>.Success(item, "Item found"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Update item")]
    public async Task<ActionResult<BaseResponse<object>>> Update(long id, [FromBody] InventoryItem item)
    {
        item.Id = id;
        var ok = await _svc.UpdateAsync(item);
        if (!ok) return NotFound(BaseResponse<object>.Fail("Item not found", 404));
        return Ok(BaseResponse<object>.Success(new { id }, "Item updated"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Delete item (soft)")]
    public async Task<ActionResult<BaseResponse<object>>> Delete(long id, [FromQuery] string updatedBy)
    {
        var ok = await _svc.DeleteAsync(id, updatedBy);
        if (!ok) return NotFound(BaseResponse<object>.Fail("Item not found", 404));
        return Ok(BaseResponse<object>.Success(new { id }, "Item deleted"));
    }
}
