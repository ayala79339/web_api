using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task Get_ReturnsCategoriesFromRepository()
        {
            var categories = new List<Category> { new() { Id = 1, CategoryName = "Toys" } };
            var repository = new Mock<ICategoryRepository>();
            repository.Setup(r => r.Get()).ReturnsAsync(categories);

            List<Category> result = await new CategoryService(repository.Object).Get();

            Assert.Same(categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            var repository = new Mock<ICategoryRepository>();
            repository.Setup(r => r.Get()).ReturnsAsync([]);

            Assert.Empty(await new CategoryService(repository.Object).Get());
        }
    }
}
