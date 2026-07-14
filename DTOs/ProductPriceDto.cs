namespace PriceComparisonAPI.DTOs;

public class ProductPriceDto
{
    public string Store { get; set; } = "";

    public decimal Price { get; set; }

    public DateTime LastUpdated { get; set; }
}