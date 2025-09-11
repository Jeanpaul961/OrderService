using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Persistence.Repositories;

public class StockRepository : IStockRepository
{
    private readonly DapperContext _context;
    public StockRepository(DapperContext context) => _context = context;

    public async Task<long> CreateAsync(StockEntry entry)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_create_stock(@ItemId,@Warehouse,@Quantity,@CreatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, entry);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        var err = root.GetProperty("errorCode").GetInt32();
        if (err != 0) throw new Exception(root.GetProperty("data").GetProperty("message").GetString());
        return root.GetProperty("data").GetProperty("id").GetInt64();
    }

    public async Task<IEnumerable<StockEntry>> GetByItemIdAsync(long itemId)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_get_stock_by_item(@ItemId);";
        var json = await con.QueryFirstAsync<string>(sql, new { ItemId = itemId });

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.GetProperty("errorCode").GetInt32() != 0)
            return Enumerable.Empty<StockEntry>();

        var data = root.GetProperty("data");
        if (data.ValueKind != System.Text.Json.JsonValueKind.Array)
            return Enumerable.Empty<StockEntry>();

        var list = new List<StockEntry>();
        foreach (var el in data.EnumerateArray())
        {
            list.Add(new StockEntry
            {
                Id = el.GetProperty("id").GetInt64(),
                ItemId = el.GetProperty("item_id").GetInt64(),
                Warehouse = el.GetProperty("warehouse").GetString()!,
                Quantity = el.GetProperty("quantity").GetInt32(),
                CreatedBy = el.GetProperty("created_by").GetString()!,
                CreatedDate = el.GetProperty("created_date").GetDateTime(),
                UpdatedBy = el.TryGetProperty("updated_by", out var ub) && ub.ValueKind == System.Text.Json.JsonValueKind.String
                    ? ub.GetString()
                    : null,
                UpdatedDate = el.TryGetProperty("updated_date", out var ud) && ud.ValueKind == System.Text.Json.JsonValueKind.String
                    ? ud.GetDateTime()
                    : null,
                IsActive = el.GetProperty("is_active").GetBoolean(),
                IsDeleted = el.GetProperty("is_deleted").GetBoolean()
            });
        }

        return list;
    }


    public async Task<bool> UpdateAsync(StockEntry entry)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_update_stock(@Id,@Warehouse,@Quantity,@UpdatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, entry);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }

    public async Task<bool> DeleteAsync(long id, string updatedBy)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_delete_stock(@Id,@UpdatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, new { Id = id, UpdatedBy = updatedBy });
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }
}
