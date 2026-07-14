using System.ComponentModel.DataAnnotations;

namespace PriceComparisonAPI.DTOs;

public class CreateProductDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }
}