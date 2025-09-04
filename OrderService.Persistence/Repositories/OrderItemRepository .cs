using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Persistence.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly DapperContext _context;
    public OrderItemRepository(DapperContext context) => _context = context;

    public async Task<long> CreateAsync(OrderItem item)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_create_order_item(@OrderId, @ProductName, @Quantity, @UnitPrice, @CreatedBy);";
        var result = await connection.QueryFirstAsync<string>(sql, item);
        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("data").GetProperty("id").GetInt64();
    }

    public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(long orderId)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_get_order_items(@OrderId);";
        return await connection.QueryAsync<OrderItem>(sql, new { OrderId = orderId });
    }

    public async Task<bool> UpdateAsync(OrderItem item)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_update_order_item(@Id, @ProductName, @Quantity, @UnitPrice, @UpdatedBy);";
        var result = await connection.QueryFirstAsync<string>(sql, item);

        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }

    public async Task<bool> DeleteAsync(long id, string updatedBy)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_delete_order_item(@Id, @UpdatedBy);";
        var result = await connection.QueryFirstAsync<string>(sql, new { Id = id, UpdatedBy = updatedBy });
        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }
}