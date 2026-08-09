using Microsoft.AspNetCore.Mvc;
using Shop.Api.Filters;
using Shop.Application.DTOs;
using Shop.Application.Interfaces;

namespace Shop.Api.Controllers;
//URL - Uniform Resource Locator - текстовий рядок, який вказує
//на місце розташування ресурса

[ApiController]
[Route("api/[controller]")]
[LogActionFilter]
public class ProductController(IProductService _productService) : ControllerBase
{
    //private readonly IProductService _productService;
    //public ProductController(IProductService productService)
    //{
    //    _productService = productService;
    //}

    //EndPoint
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = _productService.GetAllProducts();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetProductById([FromRoute] int id)
    {
        var product = _productService.GetProductById(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public IActionResult AddNewProduct(
        [FromForm] ProductCreateDto productCreateDto)
    {
        try
        {
            var product = _productService.AddProduct(productCreateDto);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                product);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }
}