using Entity.Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ProductService : IProductService
    {
        IProductRepository ProductRepository;
        public ProductService(IProductRepository ProductRepository)
        {
            this.ProductRepository = ProductRepository;
        }


        public async Task<IEnumerable<Product>> Get(string? name, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {

            return await ProductRepository.Get(name, desc, minPrice,  maxPrice,  categoryIds);
        }
    }
}
