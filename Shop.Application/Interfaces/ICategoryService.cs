using Shop.Application.DTOs;

namespace Shop.Application.Interfaces;

public interface ICategoryService
{
    CategoryReadDto AddCategory(CategoryCreateDto categoryCreateDto);

    List<CategoryReadDto> GetAllCategories();

    CategoryReadDto? GetCategoryById(int id);

    CategoryReadDto? UpdateCategory(
        int id,
        CategoryUpdateDto categoryUpdateDto);

    bool DeleteCategory(int id);

    List<CategoryReadDto>? GetParentCategories(int id);

    List<CategoryReadDto>? GetChildCategories(int id);

    List<CategoryReadDto> GetCategoryTree();
}