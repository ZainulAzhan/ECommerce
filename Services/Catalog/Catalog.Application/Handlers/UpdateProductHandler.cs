namespace Catalog.Application.Handlers;

public class UpdateProductHandler(IProductRepository productRepository)
    : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await productRepository.GetProduct(request.Id);
        if (existing is null)
        {
            throw new ApplicationException($"Product with ID {request.Id} not found.");
        }
        var brand = await productRepository.GetBrandByIdAsync(request.BrandId);
        var type = await productRepository.GetTypeByIdAsync(request.TypeId);

        if (brand is null || type is null)
        {
            throw new ApplicationException("Invalid brand or type specified.");
        }
        var updatedProduct = request.ToUpdateEntity(existing, brand, type);
        return await productRepository.UpdateProduct(updatedProduct);
    }
}
