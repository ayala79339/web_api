using Entities;
using Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, int? minPrice, int? maxPrice,
        int?[] categoryIds);       

    }
}
