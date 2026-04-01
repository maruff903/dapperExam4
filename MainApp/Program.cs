
using Dapper;
using Domain.Modelse;
using Infrastructure.Services;

var customerService = new CustomerService();
var orderService = new OrderService();


var customer = new Customer
{
    FullName = "Ali",   
};

await customerService.CreateCustomerAsync(customer);
Console.WriteLine("Customer added!");


var order = new Order
{
    CustomerId = 1,
    Amount = 200,
    CreatedAt = DateTime.Now
};

await orderService.CreateOrderAsync(order);
Console.WriteLine("Order added!");









