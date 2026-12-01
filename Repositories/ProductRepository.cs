using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        readonly AppDbContext appContext;

        public ProductRepository(AppDbContext appContext)
        {
            this.appContext = appContext;
        }

        public async Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice,
        int?[] categoryIds)
        {
            var query = appContext.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
            .OrderBy(product => product.Price);

            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip)
            .Take(skip).ToListAsync();
            var total = await query.CountAsync();
            return (products, total);
        }
    }

}
