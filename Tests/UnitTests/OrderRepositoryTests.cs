using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class OrderRepositoryTests
    {
        [Fact]
        public async Task GetById_ExistingId_ReturnsTheCorrectOrder()
        {
            // Arrange
            var order = new Order { Id = 1, TotalSum = 20 };
            var order2 = new Order { Id = 2, TotalSum = 50 };
            var orders = new List<Order> { order, order2 };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Orders).ReturnsDbSet(orders);
            var orderRepository = new OrderRepository(mockContext.Object);

            // Act
            var result = await orderRepository.GetById(2);

            // Assert
            Assert.Equal(order2, result);
        }

        [Fact]
        public async Task GetById_NotExistingId_ReturnsNull()
        {
            // Arrange
            var order = new Order { Id = 1, TotalSum = 20 };
            var orders = new List<Order> { order };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Orders).ReturnsDbSet(orders);
            var orderRepository = new OrderRepository(mockContext.Object);

            // Act
            var result = await orderRepository.GetById(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Add_NewOrder_AddsAndSavesOrder()
        {
            // Arrange
            var order = new Order { UserId = 1, TotalSum = 20 };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            var orderRepository = new OrderRepository(mockContext.Object);

            // Act
            var result = await orderRepository.Add(order);

            // Assert
            Assert.Equal(order, result);
            mockContext.Verify(c => c.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
            mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
