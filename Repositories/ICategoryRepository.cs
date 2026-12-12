using Entities;

namespace Repositories
{
    public interface ICategoryRepository
    {
        public Task<List<Category>> Get();
    }
}
