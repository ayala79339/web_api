using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task Get_Filters_ReturnsPageFromRepository()
        {
            // Arrange
            var ball = new Product { Id = 1, ProductName = "Ball", Price = 20 };
            var products = new List<Product> { ball };
            int?[] categoryIds = [1, 2];
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(r => r.Get(2, 10, "red", 5, 50, categoryIds)).ReturnsAsync((products, 11));
            var productService = new ProductService(mockRepository.Object);

            // Act
            var (items, totalCount) = await productService.Get(2, 10, "red", 5, 50, categoryIds);

            // Assert
            Assert.Equal(products, items);
            Assert.Equal(11, totalCount);
        }
    }
}
