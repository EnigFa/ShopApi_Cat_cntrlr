using Microsoft.EntityFrameworkCore;
using Shop.Application.Interfaces;
using Shop.Domain.Models;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories;

public class ProductRepository(ShopDbContext _dbContext) : IProductRepository
{
    public void Add(Product product)
    {
        _dbContext.Products.Add(product);
    }

    public List<Product> GetAll()
    {
        return _dbContext.Products
            .Include(product => product.Images)
            .ToList();
    }

    public Product? GetById(int id)
    {
        return _dbContext.Products
            .Include(product => product.Images)
            .FirstOrDefault(product => product.Id == id);
    }

    public void Save()
    {
        _dbContext.SaveChanges();
    }
}