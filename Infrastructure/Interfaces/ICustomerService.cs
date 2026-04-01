using Domain.Modelse;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{

    Task CreateCustomerAsync(Customer customer);
    Task<List<Customer>> GetCustomersAsync();
    Task<Customer> GetCustomerAsync(int id);
    Task DeleteCustomerAsync(int id);
}

