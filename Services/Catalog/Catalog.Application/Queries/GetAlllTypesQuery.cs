namespace Catalog.Application.Queries;

public record GetAllTypesQuery : IRequest<IList<TypeResponse>>
{
}
