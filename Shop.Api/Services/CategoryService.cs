using Shop.Api.DTOs;
using Shop.Api.Interfaces;
using Shop.Domain.Models;
using Shop.Infrastructure.Data;

namespace Shop.Api.Services;

public class CategoryService(ShopDbContext _dbContext) : ICategoryService
{
    public CategoryReadDto AddCategory(CategoryCreateDto categoryCreateDto)
    {
        var category = new Category
        {
            Name = categoryCreateDto.Name,
            Slug = categoryCreateDto.Slug,
            Url = categoryCreateDto.Url,
            IsActive = categoryCreateDto.IsActive,
            ParentId = categoryCreateDto.ParentId
        };

        _dbContext.Categories.Add(category);
        _dbContext.SaveChanges();

        return MapToReadDto(category);
    }

    public List<CategoryReadDto> GetAllCategories()
    {
        return _dbContext.Categories
            .Select(category => MapToReadDto(category))
            .ToList();
    }

    public CategoryReadDto? GetCategoryById(int id)
    {
        var category = _dbContext.Categories
            .FirstOrDefault(category => category.Id == id);

        if (category == null)
        {
            return null;
        }

        return MapToReadDto(category);
    }

    private static CategoryReadDto MapToReadDto(Category category)
    {
        return new CategoryReadDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Url = category.Url,
            IsActive = category.IsActive,
            ParentId = category.ParentId
        };
    }
}