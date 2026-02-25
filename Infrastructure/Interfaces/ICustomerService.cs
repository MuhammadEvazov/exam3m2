using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    public void Create(Customer customer);
    public List<Customer> GetAll();
    public Customer? GetById(int id);
    public void Update(Customer customer);
    public void Delete(int id);
}
