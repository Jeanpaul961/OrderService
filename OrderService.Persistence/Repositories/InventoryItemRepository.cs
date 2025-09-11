using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Persistence.Repositories;

public class InventoryItemRepository : IInventoryItemRepository
{
    private readonly DapperContext _context;
    public InventoryItemRepository(DapperContext context) => _context = context;

    public async Task<long> CreateAsync(InventoryItem item)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_create_item(@Sku,@Name,@Description,@UnitPrice,@CreatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, item);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        var err = root.GetProperty("errorCode").GetInt32();
        if (err != 0) throw new Exception(root.GetProperty("data").GetProperty("message").GetString());
        return root.GetProperty("data").GetProperty("id").GetInt64();
    }

    public async Task<IEnumerable<InventoryItem>> GetAllAsync()
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_get_all_items();";
        var json = await con.QueryFirstAsync<string>(sql);

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.GetProperty("errorCode").GetInt32() != 0)
            return Enumerable.Empty<InventoryItem>();

        var data = root.GetProperty("data");
        if (data.ValueKind != System.Text.Json.JsonValueKind.Array)
            return Enumerable.Empty<InventoryItem>();

        var list = new List<InventoryItem>();
        foreach (var el in data.EnumerateArray())
        {
            list.Add(new InventoryItem
            {
                Id = el.GetProperty("id").GetInt64(),
                Sku = el.GetProperty("sku").GetString()!,
                Name = el.GetProperty("name").GetString()!,
                Description = el.TryGetProperty("description", out var d) && d.ValueKind == System.Text.Json.JsonValueKind.String
                    ? d.GetString()
                    : null,
                UnitPrice = el.TryGetProperty("unit_price", out var up) && up.ValueKind == System.Text.Json.JsonValueKind.Number
                    ? up.GetDecimal()
                    : 0,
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


    public async Task<InventoryItem?> GetByIdAsync(long id)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_get_item_by_id(@Id);";
        var json = await con.QueryFirstAsync<string>(sql, new { Id = id });

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.GetProperty("errorCode").GetInt32() != 0)
            return null;

        var el = root.GetProperty("data");

        return new InventoryItem
        {
            Id = el.GetProperty("id").GetInt64(),
            Sku = el.GetProperty("sku").GetString()!,
            Name = el.GetProperty("name").GetString()!,
            Description = el.TryGetProperty("description", out var d) && d.ValueKind == System.Text.Json.JsonValueKind.String
                ? d.GetString()
                : null,
            UnitPrice = el.TryGetProperty("unit_price", out var up) && up.ValueKind == System.Text.Json.JsonValueKind.Number
                ? up.GetDecimal()
                : 0,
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
        };
    }




    public async Task<bool> UpdateAsync(InventoryItem item)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_update_item(@Id,@Sku,@Name,@Description,@UnitPrice,@UpdatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, item);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }

    public async Task<bool> DeleteAsync(long id, string updatedBy)
    {
        using var con = _context.CreateConnection();
        var sql = @"SELECT inventory.sp_delete_item(@Id,@UpdatedBy);";
        var json = await con.QueryFirstAsync<string>(sql, new { Id = id, UpdatedBy = updatedBy });
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("errorCode").GetInt32() == 0;
    }
}
