using Shop.Application.Interfaces;
using Shop.Domain.Models;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories;

public class CategoryRepository(ShopDbContext _dbContext) : ICategoryRepository
{
    public void Add(Category category)
    {
        _dbContext.Categories.Add(category);
    }

    public List<Category> GetAll()
    {
        return _dbContext.Categories.ToList();
    }

    public Category? GetById(int id)
    {
        return _dbContext.Categories
            .FirstOrDefault(category => category.Id == id);
    }

    public void Delete(Category category)
    {
        _dbContext.Categories.Remove(category);
    }

    public void Save()
    {
        _dbContext.SaveChanges();
    }
}