namespace Catalog.Application.Handlers;

public class GetAllTypesHandler(ITypeRepository typeRepository)
    : IRequestHandler<GetAllTypesQuery, IList<TypeResponse>>
{
    public async Task<IList<TypeResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
    {
        var types = await typeRepository.GetAllTypes();
        return types.ToResponseList();
    }
}
