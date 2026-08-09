using Shop.Domain.Models;

namespace Shop.Application.Interfaces;

public interface IProductRepository
{
    void Add(Product product);

    List<Product> GetAll();

    Product? GetById(int id);

    void Save();
}