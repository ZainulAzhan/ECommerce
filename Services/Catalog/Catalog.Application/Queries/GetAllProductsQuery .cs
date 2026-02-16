using Catalog.Core.Specifications;

namespace Catalog.Application.Queries;

public record GetAllProductsQuery(CatalogSpecParams CatalogSpecParams)
    : IRequest<Pagination<ProductResponse>>
{
}
