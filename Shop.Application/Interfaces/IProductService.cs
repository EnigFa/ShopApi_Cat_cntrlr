using Shop.Domain.Models;

namespace Shop.Application.Interfaces;

public interface IProductService
{
    List<Product> GetAllProducts();

    void AddProduct(Product product);
}