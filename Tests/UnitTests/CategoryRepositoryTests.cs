using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class CategoryRepositoryTests
    {
        [Fact]
        public async Task Get_ExistingCategories_ReturnsAllCategories()
        {
            // Arrange
            var category = new Category { Id = 1, CategoryName = "Toys" };
            var category2 = new Category { Id = 2, CategoryName = "Books" };
            var categories = new List<Category> { category, category2 };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Categories).ReturnsDbSet(categories);
            var categoryRepository = new CategoryRepository(mockContext.Object);

            // Act
            var result = await categoryRepository.Get();

            // Assert
            Assert.Equal(categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            var categories = new List<Category>();
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Categories).ReturnsDbSet(categories);
            var categoryRepository = new CategoryRepository(mockContext.Object);

            // Act
            var result = await categoryRepository.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
