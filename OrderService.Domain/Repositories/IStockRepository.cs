using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Repositories;

public interface  IStockRepository
{
    Task<long> CreateAsync(StockEntry entry);
    Task<IEnumerable<StockEntry>> GetByItemIdAsync(long itemId);
    Task<bool> UpdateAsync(StockEntry entry);
    Task<bool> DeleteAsync(long id, string updatedBy);
}
