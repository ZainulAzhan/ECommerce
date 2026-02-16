namespace Catalog.Application.Handlers;

public class GetProductsByIdHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product =  await productRepository.GetProduct(request.Id);
        return product.ToResponse();
    }
}
