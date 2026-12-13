using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task Get_PassesFiltersAndReturnsPageFromRepository()
        {
            int?[] categoryIds = [1, 2];
            var products = new List<Product> { new() { Id = 1, ProductName = "Ball" } };
            var repository = new Mock<IProductRepository>();
            repository.Setup(r => r.Get(2, 10, "red", 5, 50, categoryIds)).ReturnsAsync((products, 11));

            var (items, totalCount) =
                await new ProductService(repository.Object).Get(2, 10, "red", 5, 50, categoryIds);

            Assert.Same(products, items);
            Assert.Equal(11, totalCount);
        }

        [Fact]
        public async Task Get_NoMatch_ReturnsEmptyListAndZeroTotal()
        {
            var repository = new Mock<IProductRepository>();
            repository.Setup(r => r.Get(1, 10, "nothing", null, null, It.IsAny<int?[]>())).ReturnsAsync(([], 0));

            var (items, totalCount) = await new ProductService(repository.Object).Get(1, 10, "nothing", null, null, []);

            Assert.Empty(items);
            Assert.Equal(0, totalCount);
        }
    }
}
