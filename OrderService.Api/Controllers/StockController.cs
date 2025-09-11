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
public class StockController : ControllerBase
{
    private readonly StockAppService _svc;
    public StockController(StockAppService svc) => _svc = svc;

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Create stock entry for an item")]
    public async Task<ActionResult<BaseResponse<object>>> Create([FromBody] StockEntry entry)
    {
        var id = await _svc.CreateAsync(entry);
        return Ok(BaseResponse<object>.Success(new { id }, "Stock entry created"));
    }

    [HttpGet("by-item/{itemId:long}")]
    [SwaggerOperation(Summary = "Get stock entries for an item")]
    public async Task<ActionResult<BaseResponse<IEnumerable<StockEntry>>>> GetByItem(long itemId)
    {
        var list = await _svc.GetByItemIdAsync(itemId);
        return Ok(BaseResponse<IEnumerable<StockEntry>>.Success(list, "Stock fetched"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Update stock entry")]
    public async Task<ActionResult<BaseResponse<object>>> Update(long id, [FromBody] StockEntry entry)
    {
        entry.Id = id;
        var ok = await _svc.UpdateAsync(entry);
        if (!ok) return NotFound(BaseResponse<object>.Fail("Stock entry not found", 404));
        return Ok(BaseResponse<object>.Success(new { id }, "Stock updated"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = "AdminOnly")]
    [SwaggerOperation(Summary = "Delete stock entry (soft)")]
    public async Task<ActionResult<BaseResponse<object>>> Delete(long id, [FromQuery] string updatedBy)
    {
        var ok = await _svc.DeleteAsync(id, updatedBy);
        if (!ok) return NotFound(BaseResponse<object>.Fail("Stock entry not found", 404));
        return Ok(BaseResponse<object>.Success(new { id }, "Stock entry deleted"));
    }
}
