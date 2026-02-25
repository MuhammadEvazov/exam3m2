using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    public void Create(Product product);
    public List<Product> GetAll();
    public Product? GetById(int id);
    public void Update(Product product);
    public void Delete(int id);
}
