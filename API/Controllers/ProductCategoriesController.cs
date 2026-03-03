using API.DTOs;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class ProductCategoriesController(IProductCategoryService categoryService) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductCategoryDto>>> GetCategories()
    {
        var categories = await categoryService.GetCategoriesAsync();
        return Ok(categories);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductCategoryDto>> GetCategory(int id)
    {
        var category = await categoryService.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();
        return Ok(category);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost]
    public async Task<ActionResult<ProductCategoryDto>> CreateCategory(CreateProductCategoryDto dto)
    {
        var (category, error) = await categoryService.CreateCategoryAsync(dto);
        if (error != null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetCategory), new { id = category!.Id }, category);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategory(int id, CreateProductCategoryDto dto)
    {
        var (success, error) = await categoryService.UpdateCategoryAsync(id, dto);
        if (error != null) return BadRequest(new { error });
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var (success, error) = await categoryService.DeleteCategoryAsync(id);
        if (error != null) return BadRequest(new { error });
        if (!success) return NotFound();
        return NoContent();
    }
}