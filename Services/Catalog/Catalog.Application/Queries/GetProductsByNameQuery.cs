namespace Catalog.Application.Queries;

public record GetProductsByNameQuery(string Name)
    : IRequest<IList<ProductResponse>>
{
}
