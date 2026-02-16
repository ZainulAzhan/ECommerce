namespace Catalog.Application.Handlers;

public class GetProductsByNameHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsByNameQuery, IList<ProductResponse>>
{
    public async Task<IList<ProductResponse>> Handle(GetProductsByNameQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetProductsByName(request.Name);
        return products.ToResponseList();
    }
}
