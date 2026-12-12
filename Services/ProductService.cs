using Entities;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<(List<Product> Items, int TotalCount)> Get(int pageNumber, int pageSize, string? description,
            int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            return await _repo.Get(pageNumber, pageSize, description, minPrice, maxPrice, categoryIds);
        }
    }
}
