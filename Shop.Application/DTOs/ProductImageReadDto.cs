namespace Shop.Application.DTOs;

public class ProductImageReadDto
{
    public int Id { get; set; }

    public string Url { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
}