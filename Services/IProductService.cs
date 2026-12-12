using Entities;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> Items, int TotalCount)> Get(int pageNumber, int pageSize, string? description,
            int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}
