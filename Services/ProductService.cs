using PriceComparisonAPI.DTOs;
using PriceComparisonAPI.Interfaces;
using PriceComparisonAPI.Repositories;

namespace PriceComparisonAPI.Services;

public class ProductService : IProductService
{
private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public List<ProductListDto> GetAllProducts()
    {
        return _productRepository.GetAllProducts();
    }

    public ProductDetailsDto? GetProductById(int id)
    {
        return _productRepository.GetProductById(id);
    }

    public void AddProduct(CreateProductDto product)
    {
        _productRepository.AddProduct(product);
    }
}