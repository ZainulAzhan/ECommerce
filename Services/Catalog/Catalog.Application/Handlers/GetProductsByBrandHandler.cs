namespace Catalog.Application.Handlers;

public class GetProductsByBrandHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsByBrandQuery, IList<ProductResponse>>
{
    public async Task<IList<ProductResponse>> Handle(GetProductsByBrandQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetProductsByBrand(request.BrandName);
        return products.ToResponseList();
    }
}
