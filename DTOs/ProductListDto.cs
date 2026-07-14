namespace PriceComparisonAPI.DTOs;

public class ProductListDto
{
    public int Id { get; set; }

    public string Product { get; set; } = "";

    public string Brand { get; set; } = "";

    public string Category { get; set; } = "";

    public string Store { get; set; } = "";

    public decimal Price { get; set; }

    public DateTime LastUpdated { get; set; }
}