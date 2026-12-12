using Entities;
using Repositories;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo) => _repo = repo;
        public async Task<List<Category>> Get()
        {
            var list = await _repo.Get();
            return list;
        }
    }
}
