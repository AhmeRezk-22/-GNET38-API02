using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
        => Ok(await productService.GetAllProductsAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("brands")]
    public async Task<IActionResult> GetAllBrands()
        => Ok(await productService.GetAllBrandsAsync());

    [HttpGet("types")]
    public async Task<IActionResult> GetAllTypes()
        => Ok(await productService.GetAllTypesAsync());
}
