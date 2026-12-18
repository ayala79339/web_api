using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            // Arrange
            var order = new Order { Id = 5, TotalSum = 20 };
            var mockRepository = new Mock<IOrderRepository>();
            mockRepository.Setup(r => r.GetById(5)).ReturnsAsync(order);
            var orderService = new OrderService(mockRepository.Object);

            // Act
            var result = await orderService.GetById(5);

            // Assert
            Assert.Equal(order, result);
        }

        [Fact]
        public async Task Add_NewOrder_ReturnsSavedOrder()
        {
            // Arrange
            var newOrder = new Order { UserId = 1, TotalSum = 20 };
            var savedOrder = new Order { Id = 5, UserId = 1, TotalSum = 20 };
            var mockRepository = new Mock<IOrderRepository>();
            mockRepository.Setup(r => r.Add(newOrder)).ReturnsAsync(savedOrder);
            var orderService = new OrderService(mockRepository.Object);

            // Act
            var result = await orderService.Add(newOrder);

            // Assert
            Assert.Equal(savedOrder, result);
        }
    }
}
