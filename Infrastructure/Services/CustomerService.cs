using System;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Services;

public class CustomerService
{
    const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = commerse_db;
                                            Username = postgres;
                                            Password = 654321";
    // 3
    public List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select *
                    from customers
                    where registration_date between @startDate and @endDate
                    order by registration_date";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("startDate", startDate);
        command.Parameters.AddWithValue("endDate", endDate);

        var customers = new List<Customer>();
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            customers.Add(new Customer
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Address = reader.GetString(5),
                RegistrationDate = reader.GetDateTime(6)
            });
            
        }
        return customers;
    }

     // 4
     public void GetOrderCountByCustomer()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select c.first_name, c.last_name, count(o.id)
                    from customers c
                    join orders o
                    on c.id = o.customer_id
                    group by c.first_name, c.last_name";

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
}
