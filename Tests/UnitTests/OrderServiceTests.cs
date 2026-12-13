using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _repository = new();
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _service = new OrderService(_repository.Object);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            var order = new Order { Id = 5 };
            _repository.Setup(r => r.GetById(5)).ReturnsAsync(order);

            Assert.Same(order, await _service.GetById(5));
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            _repository.Setup(r => r.GetById(It.IsAny<int>())).ReturnsAsync((Order?)null);

            Assert.Null(await _service.GetById(99));
        }

        [Fact]
        public async Task Add_ReturnsOrderFromRepository()
        {
            var newOrder = new Order { UserId = 1, TotalSum = 50 };
            var savedOrder = new Order { Id = 5, UserId = 1, TotalSum = 50 };
            _repository.Setup(r => r.Add(newOrder)).ReturnsAsync(savedOrder);

            Assert.Same(savedOrder, await _service.Add(newOrder));
        }

        [Fact]
        public async Task Add_RepositoryFails_ErrorIsNotHidden()
        {
            _repository.Setup(r => r.Add(It.IsAny<Order>())).ThrowsAsync(new TimeoutException());

            await Assert.ThrowsAsync<TimeoutException>(() => _service.Add(new Order()));
        }
    }
}
