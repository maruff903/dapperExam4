using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

//2.
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context = new();
    public async Task CreateOrderAsync(Order order)
    {
        using var connection = _context.Connection();

        var sql = @"insert into orders(customer_id,amount,created_at)
                    values (@CustomerId,@Amount,@CreatedAt);";

        await connection.ExecuteAsync(sql, order);
    }

    public async Task DeleteOrderAsync(int id)
    {
        using var connection = _context.Connection();

        var sql = "delete from orders where id = @Id";

        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<Order> GetOrderByIdAsync(int id)
    {
        using var connection = _context.Connection();

        var sql = "select * from orders WHERE id = @Id";

        return await connection.QueryFirstAsync<Order>(sql, new { Id = id });
    }

    public async Task<List<Order>> GetOrdersByCustomerAsync(int customerId)
    {
        using var connection = _context.Connection();

        var sql = @"select * from orders 
                    WHERE customer_id = @CustomerId
                    ORDER BY created_at DESC";

        var result = await connection.QueryAsync<Order>(sql, new { CustomerId = customerId });

        return result.ToList();
    }

    //3.
    public async Task<List<Order>> GetOrdersWithCustomersAsync()
    {
        using var connection = _context.Connection();

        var sql = @"select 
                    o.id AS Id,
                    o.customer_id AS CustomerId,
                    o.total_amount AS TotalAmount,
                    o.created_at AS CreatedAt,
                    c.name AS CustomerName
                    from orders o
                    join customers c ON o.customer_id = c.id
                    order by o.created_at DESC;";

        var result = await connection.QueryAsync<Order>(sql);

        return result.ToList();
    }

    //4.

    public async Task<decimal> GetTotalOrdersAmountAsync()
    {
        using var connection = _context.Connection();

        var sql = "select sum(total_amount) from orders;";

        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<List<dynamic>> GetOrdersCountByCustomerAsync()
    {
        using var connection = _context.Connection();

        var sql = @"select
                    c.name AS CustomerName,
                    count(o.id) AS OrdersCount
                    from customers c
                    join orders o ON c.id = o.customer_id
                    group by c.name
                    order by OrdersCount DESC;";

        var d = await connection.QueryAsync(sql);
        return d.ToList();

    }
    public async Task<List<dynamic>> GetTopCustomersAsync()
    {
        using var connection = _context.Connection();

        var sql = @"SELECT 
                    c.name AS CustomerName,
                    SUM(o.total_amount) AS TotalSpent
                    from customers c
                    join orders o ON c.id = o.customer_id
                    group by c.name
                    order by TotalSpent DESC
                    limit 3;";

        var d = await connection.QueryAsync(sql);

        return d.ToList();
    }



}
