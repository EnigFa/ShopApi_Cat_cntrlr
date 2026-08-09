using Shop.Application.DTOs;
using Shop.Application.Interfaces;
using Shop.Domain.Models;

namespace Shop.Application.Services;

public class CategoryService(ICategoryRepository _categoryRepository) : ICategoryService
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

        _categoryRepository.Add(category);
        _categoryRepository.Save();

        return MapToReadDto(category);
    }

    public List<CategoryReadDto> GetAllCategories()
    {
        return _categoryRepository
            .GetAll()
            .Select(category => MapToReadDto(category))
            .ToList();
    }

    public CategoryReadDto? GetCategoryById(int id)
    {
        var category = _categoryRepository.GetById(id);

        if (category == null)
        {
            return null;
        }

        return MapToReadDto(category);
    }

    public CategoryReadDto? UpdateCategory(
        int id,
        CategoryUpdateDto categoryUpdateDto)
    {
        var category = _categoryRepository.GetById(id);

        if (category == null)
        {
            return null;
        }

        category.Name = categoryUpdateDto.Name;
        category.Slug = categoryUpdateDto.Slug;
        category.Url = categoryUpdateDto.Url;
        category.IsActive = categoryUpdateDto.IsActive;
        category.ParentId = categoryUpdateDto.ParentId;

        _categoryRepository.Save();

        return MapToReadDto(category);
    }

    public bool DeleteCategory(int id)
    {
        var category = _categoryRepository.GetById(id);

        if (category == null)
        {
            return false;
        }

        _categoryRepository.Delete(category);
        _categoryRepository.Save();

        return true;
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