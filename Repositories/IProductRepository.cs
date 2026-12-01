using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice,
        int?[] categoryIds);
    }
}
