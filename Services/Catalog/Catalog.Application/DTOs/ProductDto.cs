using System.ComponentModel.DataAnnotations;

namespace Catalog.Application.DTOs;

public record ProductDto(
    string Id,
    string Name,
    string Summary,
    string Description,
    string ImageFile,
    BrandDto Brand,
    TypeDto Type,
    decimal Price,
    DateTimeOffset CreatedDate
);

public record BrandDto(
    string Id,
    string Name
);
public record TypeDto(
    string Id,
    string Name
);

public record class CreateProductDto
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Summary { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public string ImageFile { get; set; }
    [Required]
    public string BrandId { get; set; }
    [Required]
    public string TypeId { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public string Price { get; set; }
}

public record class UpdateProductDto
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Summary { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public string ImageFile { get; set; }
    [Required]
    public string BrandId { get; set; }
    [Required]
    public string TypeId { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
}
