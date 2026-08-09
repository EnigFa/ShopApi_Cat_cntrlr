using Shop.Application.DTOs;

namespace Shop.Application.Interfaces;

public interface IProductService
{
    ProductReadDto AddProduct(ProductCreateDto productCreateDto);

    List<ProductReadDto> GetAllProducts();

    ProductReadDto? GetProductById(int id);
}