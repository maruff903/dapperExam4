using Domain.Modelse;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(Order order);     
    Task<Order> GetOrderByIdAsync(int id);          
    Task<List<Order>> GetOrdersByCustomerAsync(int customerId);
    Task DeleteOrderAsync(int id);
}
