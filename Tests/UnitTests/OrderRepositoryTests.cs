using Microsoft.EntityFrameworkCore;
using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class OrderRepositoryTests
    {
        private readonly Mock<AppDbContext> _context = MockDb.Create();
        private readonly OrderRepository _repository;

        public OrderRepositoryTests()
        {
            _context.Setup(c => c.Orders).ReturnsDbSet(
            [
                new Order { Id = 1, TotalSum = 20 },
                new Order { Id = 2, TotalSum = 50 }
            ]);
            _repository = new OrderRepository(_context.Object);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsMatchingOrder()
        {
            Order? order = await _repository.GetById(2);

            Assert.Equal(50, order?.TotalSum);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Assert.Null(await _repository.GetById(99));
        }

        [Fact]
        public async Task Add_AddsAndSavesOrder()
        {
            var order = new Order { UserId = 1, TotalSum = 30 };

            Order result = await _repository.Add(order);

            Assert.Same(order, result);
            _context.Verify(c => c.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Add_SaveFails_ErrorIsNotHidden()
        {
            _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.Add(new Order()));
        }
    }
}
