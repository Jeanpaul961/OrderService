using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Repositories;

public interface IOrderItemRepository
{
    Task<long> CreateAsync(OrderItem item);
    Task<IEnumerable<OrderItem>> GetByOrderIdAsync(long orderId);
    Task<bool> UpdateAsync(OrderItem item);
    Task<bool> DeleteAsync(long id, string updatedBy);
}