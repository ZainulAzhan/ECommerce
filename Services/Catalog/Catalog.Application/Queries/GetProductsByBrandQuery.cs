namespace Catalog.Application.Queries;

public record GetProductsByBrandQuery(string BrandName)
    : IRequest<IList<ProductResponse>>
{
}
