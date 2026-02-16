using Catalog.Application.DTOs;
using Catalog.Core.Specifications;

namespace Catalog.Application.Mappers;

public static class ProductMapper
{
    public static ProductResponse ToResponse(this Product product)
    {
        if (product == null) return null;
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageFile = product.ImageFile,
            Brand = product.Brand,
            Type = product.Type,
            CreatedDate = product.CreatedDate
        };
    }

    public static Pagination<ProductResponse> ToResponse(this Pagination<Product> products)
        => new Pagination<ProductResponse>
        (
            products.PageIndex,
            products.PageSize,
            products.Count,
            products.Data.Select(p => p.ToResponse()).ToList()
        );

    public static IList<ProductResponse> ToResponseList(this IEnumerable<Product> products)
        => products.Select(p => p.ToResponse()).ToList();

    public static Product ToEntity(this CreateProductCommand command, ProductBrand brand, ProductType type)
        => new Product
        {
            Name = command.Name,
            Description = command.Description,
            Summary = command.Summary,
            ImageFile = command.ImageFile,
            Price = command.Price,
            Brand = brand,
            Type = type,
            CreatedDate = DateTimeOffset.UtcNow
        };

    public static Product ToUpdateEntity(this UpdateProductCommand command, Product existing, ProductBrand brand, ProductType type)
    {
        return new Product
        {
            Id = existing.Id,
            Name = command.Name,
            Description = command.Description,
            Summary = command.Summary,
            ImageFile = command.ImageFile,
            Price = command.Price,
            Brand = brand,
            Type = type,
            CreatedDate = existing.CreatedDate
        };
    }

    public static ProductDto ToDto(this ProductResponse product)
    {     
        if (product is null) return null;
        return new ProductDto
        (
            product.Id,
            product.Name,
            product.Summary,
            product.Description,
            product.ImageFile,
            new BrandDto(product.Brand.Id, product.Brand.Name),
            new TypeDto(product.Type.Id, product.Type.Name),
            product.Price,
            product.CreatedDate
        );
    }

    public static UpdateProductCommand ToCommand(this UpdateProductDto updateProductDto, string id)
    {
        return new UpdateProductCommand
        {
            Id = id,
            Name = updateProductDto.Name,
            Summary = updateProductDto.Summary,
            Description = updateProductDto.Description,
            ImageFile = updateProductDto.ImageFile,
            Price = updateProductDto.Price,
            BrandId = updateProductDto.BrandId,
            TypeId = updateProductDto.TypeId
        };
    }
}
