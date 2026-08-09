using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Shop.Application.DTOs;
using Shop.Application.Interfaces;
using Shop.Domain.Models;

namespace Shop.Application.Services;

public class ProductService(
    IProductRepository _productRepository,
    IWebHostEnvironment _environment,
    IConfiguration _configuration) : IProductService
{
    public ProductReadDto AddProduct(ProductCreateDto productCreateDto)
    {
        var maxImages = _configuration.GetValue<int>(
            "ProductSettings:MaxImages",
            5);

        if (productCreateDto.Images.Count > maxImages)
        {
            throw new ArgumentException(
                $"A product can have a maximum of {maxImages} images.");
        }

        var product = new Product
        {
            Name = productCreateDto.Name,
            Description = productCreateDto.Description,
            Price = productCreateDto.Price,
            StockQty = productCreateDto.StockQty,
            IsActive = productCreateDto.IsActive,
            CategoryId = productCreateDto.CategoryId
        };

        var webRootPath = _environment.WebRootPath;

        if (string.IsNullOrEmpty(webRootPath))
        {
            webRootPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot");
        }

        var imagesPath = Path.Combine(
            webRootPath,
            "images",
            "products");

        Directory.CreateDirectory(imagesPath);

        for (var i = 0; i < productCreateDto.Images.Count; i++)
        {
            var image = productCreateDto.Images[i];

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(imagesPath, fileName);

            using var fileStream = new FileStream(
                filePath,
                FileMode.Create);

            image.CopyTo(fileStream);

            product.Images.Add(new ProductImage
            {
                Url = $"/images/products/{fileName}",
                IsPrimary = i == 0
            });
        }

        _productRepository.Add(product);
        _productRepository.Save();

        return MapToReadDto(product);
    }

    public List<ProductReadDto> GetAllProducts()
    {
        return _productRepository
            .GetAll()
            .Select(product => MapToReadDto(product))
            .ToList();
    }

    public ProductReadDto? GetProductById(int id)
    {
        var product = _productRepository.GetById(id);

        if (product == null)
        {
            return null;
        }

        return MapToReadDto(product);
    }

    private static ProductReadDto MapToReadDto(Product product)
    {
        return new ProductReadDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQty = product.StockQty,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            Images = product.Images
                .Select(image => new ProductImageReadDto
                {
                    Id = image.Id,
                    Url = image.Url,
                    IsPrimary = image.IsPrimary
                })
                .ToList()
        };
    }
}