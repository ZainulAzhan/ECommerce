using System.Text.Json;

namespace Catalog.Infrastructure.Data;

public class DatabaseSeeder
{
    public static async Task SeedAsync(IOptions<DatabaseSettings> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        var brands = db.GetCollection<ProductBrand>(settings.BrandsCollection);
        var types = db.GetCollection<ProductType>(settings.TypesCollection);
        var products = db.GetCollection<Product>(settings.CollectionName);

        var seedBasePath = Path.Combine("Data", "SeedData");

        // Seed Brands
        List<ProductBrand> brandList = new();
        if (await brands.CountDocumentsAsync(_ => true) == 0)
        {
            var brandData = await File.ReadAllTextAsync(Path.Combine(seedBasePath, "brands.json"));
            brandList = JsonSerializer.Deserialize<List<ProductBrand>>(brandData)!;
            await brands.InsertManyAsync(brandList);
        }
        else
        {
            brandList = await brands.Find(_ => true).ToListAsync();
        }

        // Seed Types
        List<ProductType> typeList = new();
        if (await types.CountDocumentsAsync(_ => true) == 0)
        {
            var typeData = await File.ReadAllTextAsync(Path.Combine(seedBasePath, "types.json"));
            typeList = JsonSerializer.Deserialize<List<ProductType>>(typeData)!;
            await types.InsertManyAsync(typeList);
        }
        else
        {
            typeList = await types.Find(_ => true).ToListAsync();
        }

        // Seed Products
        List<Product> productList = new();
        if (await products.CountDocumentsAsync(_ => true) == 0)
        {
            var productsData = await File.ReadAllTextAsync(Path.Combine(seedBasePath, "products.json"));
            productList = JsonSerializer.Deserialize<List<Product>>(productsData)!;
            foreach (var product in productList)
            {
                product.Id = null;
                if (product.CreatedDate == default)
                {
                    product.CreatedDate = DateTimeOffset.UtcNow;
                }
            }
            await products.InsertManyAsync(productList);
        }
        else
        {
            productList = await products.Find(_ => true).ToListAsync();
        }
    }
}
