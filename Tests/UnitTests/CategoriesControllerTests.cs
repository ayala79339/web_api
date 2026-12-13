using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoryService> _categoryService = new();
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _controller = new CategoriesController(_categoryService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ReturnsAllCategories()
        {
            _categoryService.Setup(s => s.Get()).ReturnsAsync([new Category { Id = 1, CategoryName = "צעצועים" }]);

            ActionResult<List<CategoryDTOResponse>> result = await _controller.Get();

            Assert.Equal([new CategoryDTOResponse(1, "צעצועים")], result.Value);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            _categoryService.Setup(s => s.Get()).ReturnsAsync([]);

            ActionResult<List<CategoryDTOResponse>> result = await _controller.Get();

            Assert.Equal([], result.Value);
        }
    }
}
