using Microsoft.AspNetCore.Mvc;
using Shop.Application.DTOs;
using Shop.Application.Interfaces;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class CategoryController(ICategoryService _categoryService) : ControllerBase
{
    [HttpGet]
    [Route("test")]
    public IActionResult Test()
    {
        return Ok($"Method Test"); //200 status
    }

    [HttpPost("categories")]
    public IActionResult AddCategory([FromBody] CategoryCreateDto categoryCreateDto)
    {
        var category = _categoryService.AddCategory(categoryCreateDto);

        return CreatedAtAction(
            nameof(GetCategoryById),
            new { id = category.Id },
            category);
    }

    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        var categories = _categoryService.GetAllCategories();

        return Ok(categories);
    }

    [HttpGet("categories/{id}")]
    public IActionResult GetCategoryById([FromRoute] int id)
    {
        var category = _categoryService.GetCategoryById(id);

        if (category == null)
        {
            return NotFound();
        }

        return Ok(category);
    }

    [HttpGet("categories/{id}/parents")]
    public IActionResult GetParentCategories([FromRoute] int id)
    {
        var categories = _categoryService.GetParentCategories(id);

        if (categories == null)
        {
            return NotFound();
        }

        return Ok(categories);
    }

    [HttpGet("categories/{id}/children")]
    public IActionResult GetChildCategories([FromRoute] int id)
    {
        var categories = _categoryService.GetChildCategories(id);

        if (categories == null)
        {
            return NotFound();
        }

        return Ok(categories);
    }

    [HttpGet("categories/tree")]
    public IActionResult GetCategoryTree()
    {
        var categories = _categoryService.GetCategoryTree();

        return Ok(categories);
    }

    [HttpPut("categories/{id}")]
    public IActionResult UpdateCategory(
        [FromRoute] int id,
        [FromBody] CategoryUpdateDto categoryUpdateDto)
    {
        var category = _categoryService.UpdateCategory(
            id,
            categoryUpdateDto);

        if (category == null)
        {
            return NotFound();
        }

        return Ok(category);
    }

    [HttpDelete("categories/{id}")]
    public IActionResult DeleteCategory([FromRoute] int id)
    {
        var isDeleted = _categoryService.DeleteCategory(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}