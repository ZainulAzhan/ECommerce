namespace Catalog.Application.Queries;

public record GetProductByIdQuery(string Id)
    : IRequest<ProductResponse>
{
}
