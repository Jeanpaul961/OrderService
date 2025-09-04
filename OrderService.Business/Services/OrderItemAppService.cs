using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Business.Services;

public class OrderItemAppService
{
    private readonly IOrderItemRepository _repo;

    public OrderItemAppService(IOrderItemRepository repo) => _repo = repo;

    public Task<long> CreateOrderItemAsync(OrderItem item) => _repo.CreateAsync(item);
    public Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(long orderId) => _repo.GetByOrderIdAsync(orderId);
    public Task<bool> UpdateOrderItemAsync(OrderItem item) => _repo.UpdateAsync(item);
    public Task<bool> DeleteOrderItemAsync(long id, string updatedBy) => _repo.DeleteAsync(id, updatedBy);
}
