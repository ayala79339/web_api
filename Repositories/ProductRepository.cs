using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Product> Items, int TotalCount)> Get(int pageNumber, int pageSize, string? description,
            int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            var query = _context.Products
                .Include(product => product.Category)
                .Where(product =>
                    (description == null || product.Description.Contains(description))
                    && (minPrice == null || product.Price >= minPrice)
                    && (maxPrice == null || product.Price <= maxPrice)
                    && (categoryIds.Length == 0 || categoryIds.Contains(product.CategoryId)))
                .OrderBy(product => product.Price);

            List<Product> products = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            int totalCount = await query.CountAsync();
            return (products, totalCount);
        }
    }
}
