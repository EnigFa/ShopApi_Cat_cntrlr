using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Shop.Application.DTOs;

public class ProductCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    public int StockQty { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    [Required]
    public int CategoryId { get; set; }

    public List<IFormFile> Images { get; set; } = new();
}