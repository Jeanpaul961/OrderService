using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Business.Services;

public class StockAppService
{
    private readonly IStockRepository _stock;
    public StockAppService(IStockRepository stock) => _stock = stock;

    public Task<long> CreateAsync(StockEntry entry) => _stock.CreateAsync(entry);
    public Task<IEnumerable<StockEntry>> GetByItemIdAsync(long itemId) => _stock.GetByItemIdAsync(itemId);
    public Task<bool> UpdateAsync(StockEntry entry) => _stock.UpdateAsync(entry);
    public Task<bool> DeleteAsync(long id, string updatedBy) => _stock.DeleteAsync(id, updatedBy);
}
