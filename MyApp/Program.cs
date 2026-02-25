
using Domain.Entities;
using Infrastructure.Services;

var productService = new ProductService();
var customerService = new CustomerService();
var orderService = new OrderService();

// // 1
// var products = productService.GetTheExpensiveCourse("Category A");

// foreach (var p in products)
// {
//     Console.WriteLine($"{p.Id}\t{p.Name}\t{p.Description}\t{p.Price}\t{p.Category}\t{p.StockQuantity}\t{p.Manufacturer}");
// }

// // 2
// productService.GetUniqueManufacturers();

// // 3
// var customers = customerService.GetCustomersRegisteredBetween(new DateTime(2004, 2, 5), new DateTime(2024, 9, 5));

// foreach (var c in customers)
// {
//     Console.WriteLine($"{c.Id}\t{c.FirstName}\t{c.LastName}\t{c.Email}\t{c.Phone}\t{c.Address}\t{c.RegistrationDate}");
// }

// // 4
// customerService.GetOrderCountByCustomer();

// 5
orderService.GetCustomerWithMaxOrders();

// // 6
// var orders = orderService.GetOrdersAboveAverageTotalPrice();

// foreach (var c in orders)
// {
//     Console.WriteLine($"{c.Id}\t{c.CustomerId}\t{c.ProductId}\t{c.OrderDate}\t{c.TotalPrice}");
// }

// // 7
// var orders = orderService.GetOrdersByCustomer(1);
// foreach (var c in orders)
// {
//     Console.WriteLine($"{c.Id}\t{c.CustomerId}\t{c.ProductId}\t{c.OrderDate}\t{c.TotalPrice}");
// }

// // 8
// var orders = orderService.GetNewOrdersSortedByDate();
// foreach (var c in orders)
// {
//     Console.WriteLine($"{c.Id}\t{c.CustomerId}\t{c.ProductId}\t{c.OrderDate}\t{c.TotalPrice}");
// }

// 9
orderService.datareaderGetTotalOrderValueByCustomer();