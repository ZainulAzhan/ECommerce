namespace Catalog.Application.Handlers;

public class CreateProductHandler(IProductRepository productRepository)
    : IRequestHandler<CreateProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var brand = await productRepository.GetBrandByIdAsync(request.BrandId);
        var type = await productRepository.GetTypeByIdAsync(request.TypeId);

        if (brand is null || type is null)
        {
            throw new ApplicationException("Invalid brand or type specified.");
        }
        var productEntity = request.ToEntity(brand, type);
        var newProduct = await productRepository.CreateProduct(productEntity);
        return newProduct.ToResponse();
    }
}
