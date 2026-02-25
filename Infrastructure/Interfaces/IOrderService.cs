using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    public void Create(Order order);
    public List<Order> GetAll();
    public Order? GetById(int id);
    public void Update(Order order);
    public void Delete(int id);
}
