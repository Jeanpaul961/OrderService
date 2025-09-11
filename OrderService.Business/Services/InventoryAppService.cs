using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Business.Services;

public class InventoryAppService
{
    private readonly IInventoryItemRepository _items;
    public InventoryAppService(IInventoryItemRepository items) => _items = items;

    public Task<long> CreateAsync(InventoryItem item) => _items.CreateAsync(item);
    public Task<IEnumerable<InventoryItem>> GetAllAsync() => _items.GetAllAsync();
    public Task<InventoryItem?> GetByIdAsync(long id) => _items.GetByIdAsync(id);
    public Task<bool> UpdateAsync(InventoryItem item) => _items.UpdateAsync(item);
    public Task<bool> DeleteAsync(long id, string updatedBy) => _items.DeleteAsync(id, updatedBy);
}
