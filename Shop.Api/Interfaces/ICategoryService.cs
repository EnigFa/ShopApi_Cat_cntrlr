using Shop.Api.DTOs;

namespace Shop.Api.Interfaces;

public interface ICategoryService
{
    CategoryReadDto AddCategory(CategoryCreateDto categoryCreateDto);

    List<CategoryReadDto> GetAllCategories();

    CategoryReadDto? GetCategoryById(int id);
}