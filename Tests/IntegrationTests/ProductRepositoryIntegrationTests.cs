using Entities;
using Repositories;

namespace Tests.IntegrationTests
{
    public class ProductRepositoryIntegrationTests : DatabaseTest
    {
        private readonly ProductRepository _repository;

        public ProductRepositoryIntegrationTests(DatabaseFixture fixture) : base(fixture)
        {
            _repository = new ProductRepository(Context);
        }

        [Fact]
        public async Task Get_LoadsCategoryAndExactPrice()
        {
            await SaveAndForget(CreateProduct("Ball", 19.90m, new Category { CategoryName = "Toys" }));

            var (items, _) = await _repository.Get(1, 10, null, null, null, []);

            Product product = Assert.Single(items);
            Assert.Equal(19.90m, product.Price);
            Assert.Equal("Toys", product.Category?.CategoryName);
        }

        [Fact]
        public async Task Get_AllFilters_ReturnsOnlyMatchingProduct()
        {
            var toys = new Category { CategoryName = "Toys" };
            var books = new Category { CategoryName = "Books" };
            await SaveAndForget(
                CreateProduct("red ball", 20, toys),
                CreateProduct("red car", 90, toys),
                CreateProduct("blue ball", 20, toys),
                CreateProduct("red book", 20, books));

            var (items, totalCount) = await _repository.Get(1, 10, "red", 10, 50, [toys.Id]);

            Assert.Equal(["red ball"], items.Select(p => p.ProductName));
            Assert.Equal(1, totalCount);
        }

        [Fact]
        public async Task Get_SecondPage_ReturnsNextItemsAndFullCount()
        {
            var toys = new Category { CategoryName = "Toys" };
            await SaveAndForget(
                CreateProduct("expensive", 30, toys), CreateProduct("cheap", 10, toys), CreateProduct("middle", 20, toys));

            var (items, totalCount) = await _repository.Get(2, 2, null, null, null, []);

            Assert.Equal(["expensive"], items.Select(p => p.ProductName));
            Assert.Equal(3, totalCount);
        }

        [Fact]
        public async Task Get_HebrewDescription_IsFound()
        {
            var toys = new Category { CategoryName = "צעצועים" };
            await SaveAndForget(CreateProduct("כדור אדום", 20, toys), CreateProduct("מכונית", 30, toys));

            var (items, _) = await _repository.Get(1, 10, "אדום", null, null, []);

            Assert.Equal(["כדור אדום"], items.Select(p => p.ProductName));
        }

        [Fact]
        public async Task Get_EmptyTable_ReturnsEmptyPage()
        {
            var (items, totalCount) = await _repository.Get(1, 10, null, null, null, []);

            Assert.Empty(items);
            Assert.Equal(0, totalCount);
        }

        private static Product CreateProduct(string name, decimal price, Category category)
        {
            return new Product
            {
                ProductName = name, Price = price, Description = name, ImageName = "image.jpg", Category = category
            };
        }
    }
}
