using Entity.Models;

namespace Repository
{
    public interface IProductRepository
    {
         Task<IEnumerable<Product>> Get(string? name, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
        
    }
}