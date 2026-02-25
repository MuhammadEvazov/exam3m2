using System;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService
{
        const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = commerse_db;
                                            Username = postgres;
                                            Password = 654321";


    // 5
     public void GetCustomerWithMaxOrders()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select c.first_name, c.last_name, count(o.id) as maxOrder
                    from customers c
                    join orders o on c.id = o.customer_id
                    group by c.first_name, c.last_name
                    order by maxOrder desc
                    limit 1;";

        using var command = new NpgsqlCommand(sql, connection);

        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string firstName = reader.GetString(0);
            string lastName = reader.GetString(1);
            int cntCustomers = reader.GetInt32(2);
            
             Console.WriteLine($"{firstName}\t{lastName}\t{cntCustomers}");
        }
       
    }        

    // 6
    public List<Order> GetOrdersAboveAverageTotalPrice()
{
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();

    var sql = @"select id, customer_id, product_id, order_date, total_price
                from orders
                where total_price > (
                    select avg(total_price) from orders
                );";

    using var command = new NpgsqlCommand(sql, connection);

    using var reader = command.ExecuteReader();
    var orders = new List<Order>();

    while (reader.Read())
    {
        orders.Add(new Order
        {
            Id = reader.GetInt32(0),
            CustomerId = reader.GetInt32(1),
            ProductId = reader.GetInt32(2),
            OrderDate = reader.GetDateTime(3),
            TotalPrice = reader.GetDecimal(4)
        });
    }

    return orders;
}          

    // 7
    public List<Order> GetOrdersByCustomer(int customerId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select o.id, o.customer_id, o.product_id, o.order_date, o.total_price
                    FROM orders o
                    join customers c
                    on o.customer_id = c.id
                    where o.customer_Id = @customerId
                    ";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("customerId", customerId);
        var orders = new List <Order>();
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = reader.GetInt32(0),
                CustomerId = reader.GetInt32(1),
                ProductId = reader.GetInt32(2),
                OrderDate = reader.GetDateTime(3),
                TotalPrice = reader.GetDecimal(4)
            });   
        }
        return orders;
    }     

    // 8
     public List<Order> GetNewOrdersSortedByDate()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select id, customer_id, product_id, order_date, total_price
                    FROM orders 
                    WHERE status = 'новый'
                    order by order_date
                    ";

        using var command = new NpgsqlCommand(sql, connection);
        var orders = new List <Order>();
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = reader.GetInt32(0),
                CustomerId = reader.GetInt32(1),
                ProductId = reader.GetInt32(2),
                OrderDate = reader.GetDateTime(3),
                TotalPrice = reader.GetDecimal(4)
            });   
        }
        return orders;
    }  

    // 9
    public void datareaderGetTotalOrderValueByCustomer()
{
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();

    var sql = @"
        select c.first_name, c.last_name, sum(o.total_price) as total_order
        from customers c
        join orders o 
        on c.id = o.customer_id
        group by c.id, c.first_name, c.last_name";

    using var command = new NpgsqlCommand(sql, connection);
    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        string firstName = reader.GetString(0);
        string lastName = reader.GetString(1);
        decimal totalValue = reader.GetDecimal(2);

        Console.WriteLine($"{firstName} {lastName}  Total_Order: {totalValue}");
    }
}
}


