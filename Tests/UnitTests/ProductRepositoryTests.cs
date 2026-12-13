using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class ProductRepositoryTests
    {
        private const int AllProducts = 100;

        private readonly ProductRepository _repository;

        public ProductRepositoryTests()
        {
            Mock<AppDbContext> context = MockDb.Create();
            context.Setup(c => c.Products).ReturnsDbSet(
            [
                new Product { Id = 1, Price = 30, CategoryId = 1, Description = "red ball" },
                new Product { Id = 2, Price = 10, CategoryId = 2, Description = "blue book" },
                new Product { Id = 3, Price = 20, CategoryId = 1, Description = "red car" },
                new Product { Id = 4, Price = 40, CategoryId = 3, Description = "green hat" }
            ]);
            _repository = new ProductRepository(context.Object);
        }

        [Fact]
        public async Task Get_NoFilters_ReturnsAllOrderedByPrice()
        {
            var (items, totalCount) = await _repository.Get(1, AllProducts, null, null, null, []);

            Assert.Equal([2, 3, 1, 4], items.Select(p => p.Id));
            Assert.Equal(4, totalCount);
        }

        [Fact]
        public async Task Get_Description_ReturnsProductsContainingText()
        {
            var (items, totalCount) = await _repository.Get(1, AllProducts, "red", null, null, []);

            Assert.Equal([3, 1], items.Select(p => p.Id));
            Assert.Equal(2, totalCount);
        }

        [Fact]
        public async Task Get_PriceRange_IncludesBothLimits()
        {
            var (items, _) = await _repository.Get(1, AllProducts, null, 20, 30, []);

            Assert.Equal([3, 1], items.Select(p => p.Id));
        }

        [Fact]
        public async Task Get_CategoryIds_ReturnsProductsInThoseCategories()
        {
            var (items, _) = await _repository.Get(1, AllProducts, null, null, null, [2, 3]);

            Assert.Equal([2, 4], items.Select(p => p.Id));
        }

        [Fact]
        public async Task Get_SecondPage_ReturnsNextItemsAndFullCount()
        {
            var (items, totalCount) = await _repository.Get(2, 3, null, null, null, []);

            Assert.Equal([4], items.Select(p => p.Id));
            Assert.Equal(4, totalCount);
        }

        [Fact]
        public async Task Get_NoMatch_ReturnsEmptyPage()
        {
            var (items, totalCount) = await _repository.Get(1, AllProducts, "nothing", null, null, []);

            Assert.Empty(items);
            Assert.Equal(0, totalCount);
        }

        [Fact]
        public async Task Get_AllFilters_ReturnsProductsMatchingEveryFilter()
        {
            var (items, _) = await _repository.Get(1, AllProducts, "red", 25, 35, [1]);

            Assert.Equal([1], items.Select(p => p.Id));
        }

        [Fact]
        public async Task Get_MinPriceAboveMaxPrice_ReturnsNothing()
        {
            var (items, totalCount) = await _repository.Get(1, AllProducts, null, 100, 10, []);

            Assert.Empty(items);
            Assert.Equal(0, totalCount);
        }

        [Fact]
        public async Task Get_UnknownCategory_ReturnsNothing()
        {
            var (items, _) = await _repository.Get(1, AllProducts, null, null, null, [99]);

            Assert.Empty(items);
        }

        [Fact]
        public async Task Get_PageAfterLast_ReturnsNoItemsButFullCount()
        {
            var (items, totalCount) = await _repository.Get(5, 2, null, null, null, []);

            Assert.Empty(items);
            Assert.Equal(4, totalCount);
        }
    }
}
