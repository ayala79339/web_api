using Entities; 
using Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;
        public async Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice,
        int?[] categoryIds)
        {
            var list = await _repo.Get(position, skip, desc, minPrice, maxPrice, categoryIds);
            return list;
        }


    }
}
