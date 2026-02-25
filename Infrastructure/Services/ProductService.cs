using System;
using System.Data;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Services;

public class ProductService
{
    const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = commerse_db;
                                            Username = postgres;
                                            Password = 654321";
    // 1
    public List<Product> GetTheExpensiveCourse(string category)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select *
                    from products
                    where category = @category
                    ";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("category", category);
        var products = new List <Product>();
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Category = reader.GetString(4),
                StockQuantity = reader.GetInt32(5),
                Manufacturer = reader.GetString(6) 
            });   
        }
        return products;
    }

    // 2
    public void GetUniqueManufacturers()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @$"select distinct manufacturer
                    from products";

        using var command = new NpgsqlCommand(sql, connection);
        var products = new List <Product>();
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string manufacturer = reader.GetString(0);

            Console.WriteLine($"{manufacturer}");
        }
    }

}






