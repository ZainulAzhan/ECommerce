using Catalog.Core.Specifications;

namespace Catalog.Application.Handlers;

public class GetAllProductsHandler(IProductRepository productRepository)
    : IRequestHandler<GetAllProductsQuery, Pagination<ProductResponse>>
{
    public async Task<Pagination<ProductResponse>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetProducts(request.CatalogSpecParams);
        var productResponseList = products.ToResponse();
        return productResponseList;
    }
}
