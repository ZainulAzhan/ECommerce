namespace Catalog.Application.Handlers;

public class DeleteProductHandler(IProductRepository productRepository) : IRequestHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await productRepository.GetProduct(request.Id);
        if (existing is null)
        {
            throw new ApplicationException($"Product with ID {request.Id} not found.");
        }
        return await productRepository.DeleteProduct(request.Id);
    }
}
