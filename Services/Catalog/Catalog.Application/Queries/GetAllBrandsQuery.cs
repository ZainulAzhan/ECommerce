namespace Catalog.Application.Queries;

public record GetAllBrandsQuery : IRequest<IList<BrandResponse>>
{
}
