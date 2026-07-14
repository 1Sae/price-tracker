using Microsoft.AspNetCore.Mvc;
using PriceComparisonAPI.DTOs;
using PriceComparisonAPI.Interfaces;
using PriceComparisonAPI.Services;

namespace PriceComparisonAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetProducts()
    {
        List<ProductListDto> products =
            _productService.GetAllProducts();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetProductById(int id)
    {
        ProductDetailsDto? product =
            _productService.GetProductById(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public IActionResult AddProduct(CreateProductDto product)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Product name is Required");
        }

        _productService.AddProduct(product);

        return Ok("Product added successfully.");
    }
    
    [HttpGet("error")]
    public IActionResult TestError()
    {
        throw new Exception("This is a test exception.");
    }
    
}