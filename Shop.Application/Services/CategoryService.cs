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

    public List<CategoryReadDto>? GetParentCategories(int id)
    {
        var categories = _categoryRepository.GetAll();

        var category = categories.FirstOrDefault(c => c.Id == id);

        if (category == null)
        {
            return null;
        }

        var parentCategories = new List<Category>();
        var parentId = category.ParentId;

        while (parentId != null)
        {
            var parentCategory = categories
                .FirstOrDefault(c => c.Id == parentId);

            if (parentCategory == null)
            {
                break;
            }

            parentCategories.Insert(0, parentCategory);
            parentId = parentCategory.ParentId;
        }

        return parentCategories
            .Select(parentCategory => MapToReadDto(parentCategory))
            .ToList();
    }

    public List<CategoryReadDto>? GetChildCategories(int id)
    {
        var categories = _categoryRepository.GetAll();

        var category = categories.FirstOrDefault(c => c.Id == id);

        if (category == null)
        {
            return null;
        }

        var childCategories = new List<Category>();

        AddChildCategories(
            category.Id,
            categories,
            childCategories);

        return childCategories
            .Select(childCategory => MapToReadDto(childCategory))
            .ToList();
    }

    public List<CategoryReadDto> GetCategoryTree()
    {
        var categories = _categoryRepository.GetAll();

        var rootCategories = categories
            .Where(category => category.ParentId == null)
            .ToList();

        return rootCategories
            .Select(rootCategory => BuildCategoryTree(
                rootCategory,
                categories))
            .ToList();
    }

    private static void AddChildCategories(
        int parentId,
        List<Category> categories,
        List<Category> childCategories)
    {
        var directChildren = categories
            .Where(category => category.ParentId == parentId)
            .ToList();

        foreach (var childCategory in directChildren)
        {
            childCategories.Add(childCategory);

            AddChildCategories(
                childCategory.Id,
                categories,
                childCategories);
        }
    }

    private static CategoryReadDto BuildCategoryTree(
        Category category,
        List<Category> categories)
    {
        var categoryDto = MapToReadDto(category);

        var childCategories = categories
            .Where(childCategory => childCategory.ParentId == category.Id)
            .ToList();

        categoryDto.SubCategories = childCategories
            .Select(childCategory => BuildCategoryTree(
                childCategory,
                categories))
            .ToList();

        return categoryDto;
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