using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Repositories
{

    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(long id);
        Task<long> CreateAsync(Order order);
        Task<bool> UpdateAsync(Order order);
        Task<bool> DeleteAsync(long id, string updatedBy);
        Task<IEnumerable<Order>> GetAllAsync();
    }
}