using Entity.Models;

namespace Service
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> Get(string? name, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);

 
   }
}