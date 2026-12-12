using Entities;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> Get(int pageNumber, int pageSize, string? description,
            int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}
