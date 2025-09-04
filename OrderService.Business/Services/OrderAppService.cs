using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace OrderService.Business.Services;

public class OrderAppService   // 👈 new name
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderAppService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<long> CreateOrderAsync(Order order)
    {
        return await _unitOfWork.Orders.CreateAsync(order);
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    => await _unitOfWork.Orders.GetAllAsync();

    public async Task<Order?> GetOrderByIdAsync(long id)
        => await _unitOfWork.Orders.GetByIdAsync(id);

    public async Task<bool> UpdateOrderAsync(Order order)
        => await _unitOfWork.Orders.UpdateAsync(order);

    public async Task<bool> DeleteOrderAsync(long id, string updatedBy)
        => await _unitOfWork.Orders.DeleteAsync(id, updatedBy);

}