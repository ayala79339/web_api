using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _productService = new();
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _controller = new ProductsController(_productService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task GetProducts_ReturnsFirstPageWithCategoryNamesAndTotal()
        {
            var ball = new Product { Id = 1, ProductName = "Ball", Price = 19.90m, Category = new Category { CategoryName = "Toys" } };
            SetUpFirstPage([ball], 11);

            ActionResult<ProductsPageDTOResponse> result = await _controller.GetProducts();

            ProductDTOResponse product = Assert.Single(result.Value?.Items ?? []);
            Assert.Equal("Toys", product.CategoryName);
            Assert.Equal(19.90m, product.Price);
            Assert.Equal(11, result.Value?.TotalCount);
        }

        [Fact]
        public async Task GetProducts_NoProducts_ReturnsEmptyPage()
        {
            SetUpFirstPage([], 0);

            ActionResult<ProductsPageDTOResponse> result = await _controller.GetProducts();

            Assert.NotNull(result.Value);
            Assert.Empty(result.Value.Items);
            Assert.Equal(0, result.Value.TotalCount);
        }

        private void SetUpFirstPage(List<Product> products, int totalCount)
        {
            _productService.Setup(s => s.Get(1, 10, null, null, null, It.Is<int?[]>(ids => ids.Length == 0)))
                .ReturnsAsync((products, totalCount));
        }
    }
}
