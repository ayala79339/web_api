using Entities;
using Repositories;

namespace Tests.IntegrationTests
{
    public class CategoryRepositoryIntegrationTests : DatabaseTest
    {
        public CategoryRepositoryIntegrationTests(DatabaseFixture fixture) : base(fixture) { }

        [Fact]
        public async Task Get_ReturnsSavedCategories()
        {
            await SaveAndForget(new Category { CategoryName = "צעצועים" }, new Category { CategoryName = "Books" });

            List<Category> categories = await new CategoryRepository(Context).Get();

            Assert.Equal(["Books", "צעצועים"], categories.Select(c => c.CategoryName).Order(StringComparer.Ordinal));
        }

        [Fact]
        public async Task Get_EmptyTable_ReturnsEmptyList()
        {
            Assert.Empty(await new CategoryRepository(Context).Get());
        }
    }
}
