namespace PriceComparisonAPI.DTOs;

public class ProductDetailsDto
{
    public int Id { get; set; }

    public string Product { get; set; } = "";

    public string Brand { get; set; } = "";

    public string Category { get; set; } = "";

    public string? ImageUrl { get; set; }

    public List<ProductPriceDto> Prices { get; set; } = new();
}