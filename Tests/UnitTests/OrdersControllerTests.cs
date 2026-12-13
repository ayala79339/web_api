using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _orderService = new();
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _controller = new OrdersController(_orderService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOrderWithNames()
        {
            _orderService.Setup(s => s.GetById(5)).ReturnsAsync(CreateSavedOrder());

            ActionResult<OrderDTOResponse> result = await _controller.Get(5);

            Assert.Equal("Dana Levi", result.Value?.UserName);
            Assert.Equal([new OrderItemDTOResponse(3, 2, "Ball")], result.Value?.OrderItems);
        }

        [Fact]
        public async Task Get_UnknownId_ReturnsNotFound()
        {
            _orderService.Setup(s => s.GetById(99)).ReturnsAsync((Order?)null);

            ActionResult<OrderDTOResponse> result = await _controller.Get(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedWithNames()
        {
            var request = new OrderDTORequest(20, new DateTime(2026, 12, 13), 1, [new OrderItemDTORequest(3, 2)]);
            _orderService.Setup(s => s.Add(It.Is<Order>(o => o.UserId == 1 && o.OrderItems.Single().ProductId == 3)))
                .ReturnsAsync(new Order { Id = 5 });
            _orderService.Setup(s => s.GetById(5)).ReturnsAsync(CreateSavedOrder());

            ActionResult<OrderDTOResponse> result = await _controller.Post(request);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(5, created.RouteValues?["id"]);
            Assert.Equal("Dana Levi", Assert.IsType<OrderDTOResponse>(created.Value).UserName);
        }

        private static Order CreateSavedOrder()
        {
            return new Order
            {
                Id = 5, UserId = 1, TotalSum = 20,
                User = new User { Id = 1, FirstName = "Dana", LastName = "Levi" },
                OrderItems = [new OrderItem { ProductId = 3, Quantity = 2, Product = new Product { ProductName = "Ball" } }]
            };
        }
    }
}
