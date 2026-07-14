using PriceComparisonAPI.DTOs;

namespace PriceComparisonAPI.Interfaces;

public interface IProductRepository
{
    List<ProductListDto> GetAllProducts();

    ProductDetailsDto? GetProductById(int id);

    void AddProduct(CreateProductDto product);
}