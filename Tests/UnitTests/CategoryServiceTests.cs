using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task Get_ExistingCategories_ReturnsCategoriesFromRepository()
        {
            // Arrange
            var category = new Category { Id = 1, CategoryName = "Toys" };
            var categories = new List<Category> { category };
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(r => r.Get()).ReturnsAsync(categories);
            var categoryService = new CategoryService(mockRepository.Object);

            // Act
            var result = await categoryService.Get();

            // Assert
            Assert.Equal(categories, result);
        }
    }
}
