using Catalog.Core.Specifications;
using MongoDB.Bson;

namespace Catalog.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<ProductBrand> _brands;
    private readonly IMongoCollection<Product> _products;
    private readonly IMongoCollection<ProductType> _types;
    public ProductRepository(IOptions<DatabaseSettings> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _brands = db.GetCollection<ProductBrand>(settings.BrandsCollection);
        _types = db.GetCollection<ProductType>(settings.TypesCollection);
        _products = db.GetCollection<Product>(settings.CollectionName);
    }

    public async Task<Product> CreateProduct(Product product)
    {
        await _products.InsertOneAsync(product);
        return product;
    }

    public async Task<bool> DeleteProduct(string productId)
    {
        var deletedProduct = await _products.DeleteOneAsync(x => x.Id == productId);
        return deletedProduct.IsAcknowledged && deletedProduct.DeletedCount > 0;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _products.Find(_ => true).ToListAsync();
    }

    public async Task<Product> GetProduct(string productId)
    {
        return await _products.Find(x => x.Id == productId).FirstOrDefaultAsync();
    }

    public async Task<ProductBrand> GetBrandByIdAsync(string brandId)
    {
        return await _brands.Find(x => x.Id == brandId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrand(string name)
    {
        return await _products.Find(x =>
            x.Brand.Name.ToLower() == name.ToLower()).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByName(string name)
    {
        var filter = Builders<Product>.Filter.Regex(x => x.Name, new BsonRegularExpression($".*{name}.*", "i"));
        return await _products.Find(filter).ToListAsync();
    }

    public async Task<Pagination<Product>> GetProducts(CatalogSpecParams catalogSpecParams)
    {
        var builder = Builders<Product>.Filter;
        var filter = builder.Empty;
        if (!string.IsNullOrEmpty(catalogSpecParams.Search))
        {
            filter &= builder.Where(p => p.Name.ToLower().Contains(catalogSpecParams.Search.ToLower()));
        }
        if (!string.IsNullOrEmpty(catalogSpecParams.BrandId))
        {
            filter &= builder.Eq(p => p.Brand.Id, catalogSpecParams.BrandId);
        }
        if (!string.IsNullOrEmpty(catalogSpecParams.TypeId))
        {
            filter &= builder.Eq(p => p.Type.Id, catalogSpecParams.TypeId);
        }
        var totalItems = _products.CountDocuments(filter);
        var data = await ApplyDataFilters(catalogSpecParams, filter);
        return new Pagination<Product>(
            catalogSpecParams.PageIndex,
            catalogSpecParams.PageSize,
            (int)totalItems,
            data);
    }

    public async Task<ProductType> GetTypeByIdAsync(string typeId)
    {
        return await _types.Find(x => x.Id == typeId).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateProduct(Product product)
    {
        var updatedProduct = await _products.ReplaceOneAsync(x => x.Id == product.Id, product);
        return updatedProduct.IsAcknowledged && updatedProduct.ModifiedCount > 0;
    }

    private async Task<IReadOnlyCollection<Product>> ApplyDataFilters(CatalogSpecParams catalogSpecParams, FilterDefinition<Product> filter)
    {
        var sortData = Builders<Product>.Sort.Ascending("Name");
        if (!string.IsNullOrEmpty(catalogSpecParams.Sort))
        {
            sortData = catalogSpecParams.Sort switch
            {
                "priceAsc" => Builders<Product>.Sort.Ascending(p => p.Price),
                "priceDesc" => Builders<Product>.Sort.Descending(p => p.Price),
                _ => Builders<Product>.Sort.Descending(p => p.Name)
            };
        }
        return await _products.Find(filter)
            .Sort(sortData)
            .Skip((catalogSpecParams.PageIndex - 1) * catalogSpecParams.PageSize)
            .Limit(catalogSpecParams.PageSize)
            .ToListAsync();
    }
}
