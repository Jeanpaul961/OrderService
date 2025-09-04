using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;


namespace OrderService.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DapperContext _context;

    public OrderRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(long id)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_get_order_by_id(@Id);";
        var result = await connection.QueryFirstOrDefaultAsync<string>(sql, new { Id = id });
        return result == null ? null : System.Text.Json.JsonSerializer.Deserialize<Order>(result);
    }

    public async Task<long> CreateAsync(Order order)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_create_order(@CustomerName, @OrderDate, @CreatedBy, @TotalAmount, @Status);";
        var result = await connection.QueryFirstAsync<string>(sql, new
        {
            order.CustomerName,
            order.OrderDate,
            order.CreatedBy,
            order.TotalAmount,
            order.Status
        });

        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("data").GetProperty("id").GetInt64();
    }

    public async Task<bool> UpdateAsync(Order order)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_update_order(@Id, @CustomerName, @OrderDate, @Status, @UpdatedBy);";
        var result = await connection.QueryFirstAsync<string>(sql, new
        {
            order.Id,
            order.CustomerName,
            order.OrderDate,
            order.Status,
            order.UpdatedBy
        });

        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }

    public async Task<bool> DeleteAsync(long id, string updatedBy)
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_delete_order(@Id, @UpdatedBy);";
        var result = await connection.QueryFirstAsync<string>(sql, new { Id = id, UpdatedBy = updatedBy });

        var json = System.Text.Json.JsonDocument.Parse(result);
        return json.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();
        var sql = @"SELECT * FROM ""order"".sp_get_all_orders();";
        var result = await connection.QueryAsync<Order>(sql);
        return result;
    }
}