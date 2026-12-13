using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class CategoryRepositoryTests
    {
        private readonly Mock<AppDbContext> _context = MockDb.Create();

        [Fact]
        public async Task Get_ReturnsAllCategories()
        {
            _context.Setup(c => c.Categories).ReturnsDbSet(
            [
                new Category { Id = 1, CategoryName = "Toys" },
                new Category { Id = 2, CategoryName = "Books" }
            ]);

            List<Category> categories = await new CategoryRepository(_context.Object).Get();

            Assert.Equal(["Toys", "Books"], categories.Select(c => c.CategoryName));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            _context.Setup(c => c.Categories).ReturnsDbSet([]);

            Assert.Empty(await new CategoryRepository(_context.Object).Get());
        }
    }
}
