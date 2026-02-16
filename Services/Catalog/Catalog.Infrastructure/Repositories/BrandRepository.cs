namespace Catalog.Infrastructure.Repositories;

public class BrandRepository : IBrandRepository
{
    private readonly IMongoCollection<ProductBrand> _brands;
    public BrandRepository(IOptions<DatabaseSettings> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _brands = db.GetCollection<ProductBrand>(settings.BrandsCollection);
    }

    public async Task<IEnumerable<ProductBrand>> GetAllBrands()
    {
        return await _brands.Find(_ => true).ToListAsync();
    }

    public Task<ProductBrand> GetBrandAsync(string id)
    {
        return _brands.Find(x => x.Id == id).FirstOrDefaultAsync();
    }
}
