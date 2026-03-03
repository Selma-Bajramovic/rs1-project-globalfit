using API.DTOs;
using API.Helpers;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class ProductsController(IProductService productService) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] ProductParams productParams)
    {
        var products = await productService.GetProductsAsync(productParams);
        Response.Headers.Append("X-Pagination",
            System.Text.Json.JsonSerializer.Serialize(new
            {
                products.CurrentPage,
                products.TotalPages,
                products.PageSize,
                products.TotalCount
            }));
        return Ok(products.Items);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto dto)
    {
        var (product, error) = await productService.CreateProductAsync(dto);
        if (error != null) return BadRequest(new { error });
        return CreatedAtAction(nameof(GetProduct), new { id = product!.Id }, product);
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProduct(int id, UpdateProductDto dto)
    {
        var (success, error) = await productService.UpdateProductAsync(id, dto);
        if (error != null) return BadRequest(new { error });
        if (!success) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin,Moderator")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        var result = await productService.DeleteProductAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}