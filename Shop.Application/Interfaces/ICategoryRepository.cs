using Shop.Domain.Models;

namespace Shop.Application.Interfaces;

public interface ICategoryRepository
{
    void Add(Category category);

    List<Category> GetAll();

    Category? GetById(int id);

    void Delete(Category category);

    void Save();
}