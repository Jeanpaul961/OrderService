using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Repositories;

public  interface  IInventoryItemRepository
{
    Task<long> CreateAsync(InventoryItem item);
    Task<IEnumerable<InventoryItem>> GetAllAsync();
    Task<InventoryItem?> GetByIdAsync(long id);
    Task<bool> UpdateAsync(InventoryItem item);
    Task<bool> DeleteAsync(long id, string updatedBy);
}
