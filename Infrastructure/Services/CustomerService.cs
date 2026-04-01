using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

//1.
public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context = new();


    public async Task CreateCustomerAsync(Customer customer)
    {
        using var connection = _context.Connection();

        var sql = @"insert into customers (fullname)
                    values (@FullName);";

        await connection.ExecuteAsync(sql, customer);
    }


    public async Task DeleteCustomerAsync(int id)
    {
        using var connection = _context.Connection();

        var sql = "delete from customers where id = @Id";

        await connection.ExecuteAsync(sql, new { Id = id });
    }


    public async Task<Customer> GetCustomerAsync(int id)
    {
        using var connection = _context.Connection();

        var sql = "select * from customers where id = @Id";

        return await connection.QueryFirstAsync<Customer>(sql, new { Id = id });
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        using var connection = _context.Connection();

        var sql = "select * from customers order by id";

        var result = await connection.QueryAsync<Customer>(sql);

        return result.ToList();
    }
}


