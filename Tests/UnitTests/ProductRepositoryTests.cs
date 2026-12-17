using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class ProductRepositoryTests
    {
        [Fact]
        public async Task Get_Description_ReturnsOnlyMatchingProducts()
        {
            // Arrange
            var ball = new Product { Id = 1, Price = 10, Description = "red ball" };
            var book = new Product { Id = 2, Price = 20, Description = "blue book" };
            var products = new List<Product> { ball, book };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(1, 10, "book", null, null, []);

            // Assert
            Assert.Equal(new List<Product> { book }, items);
            Assert.Equal(1, totalCount);
        }

        [Fact]
        public async Task Get_PriceRange_ReturnsProductsIncludingBothLimits()
        {
            // Arrange
            var tooCheap = new Product { Id = 1, Price = 19 };
            var minPrice = new Product { Id = 2, Price = 20 };
            var maxPrice = new Product { Id = 3, Price = 30 };
            var tooExpensive = new Product { Id = 4, Price = 31 };
            var products = new List<Product> { tooCheap, minPrice, maxPrice, tooExpensive };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(1, 10, null, 20, 30, []);

            // Assert
            Assert.Equal(new List<Product> { minPrice, maxPrice }, items);
            Assert.Equal(2, totalCount);
        }

        [Fact]
        public async Task Get_Category_ReturnsOnlyProductsInCategory()
        {
            // Arrange
            var ball = new Product { Id = 1, Price = 10, CategoryId = 1 };
            var book = new Product { Id = 2, Price = 20, CategoryId = 2 };
            var products = new List<Product> { ball, book };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(1, 10, null, null, null, [2]);

            // Assert
            Assert.Equal(new List<Product> { book }, items);
            Assert.Equal(1, totalCount);
        }

        [Fact]
        public async Task Get_NoMatchingProduct_ReturnsEmptyList()
        {
            // Arrange
            var ball = new Product { Id = 1, Price = 10, Description = "red ball" };
            var products = new List<Product> { ball };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(1, 10, "computer", null, null, []);

            // Assert
            Assert.Empty(items);
            Assert.Equal(0, totalCount);
        }

        [Fact]
        public async Task Get_NoFilters_ReturnsAllProductsSortedByPrice()
        {
            // Arrange
            var expensive = new Product { Id = 1, Price = 30 };
            var cheap = new Product { Id = 2, Price = 10 };
            var middle = new Product { Id = 3, Price = 20 };
            var products = new List<Product> { expensive, cheap, middle };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(1, 10, null, null, null, []);

            // Assert
            Assert.Equal(new List<Product> { cheap, middle, expensive }, items);
            Assert.Equal(3, totalCount);
        }

        [Fact]
        public async Task Get_SecondPage_ReturnsNextProductsAndFullCount()
        {
            // Arrange
            var cheap = new Product { Id = 1, Price = 10 };
            var middle = new Product { Id = 2, Price = 20 };
            var expensive = new Product { Id = 3, Price = 30 };
            var products = new List<Product> { cheap, middle, expensive };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Products).ReturnsDbSet(products);
            var productRepository = new ProductRepository(mockContext.Object);

            // Act
            var (items, totalCount) = await productRepository.Get(2, 2, null, null, null, []);

            // Assert
            Assert.Equal(new List<Product> { expensive }, items);
            Assert.Equal(3, totalCount);
        }
    }
}
