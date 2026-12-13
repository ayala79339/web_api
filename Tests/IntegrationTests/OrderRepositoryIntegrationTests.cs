using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Tests.IntegrationTests
{
    public class OrderRepositoryIntegrationTests : DatabaseTest
    {
        private readonly OrderRepository _repository;

        public OrderRepositoryIntegrationTests(DatabaseFixture fixture) : base(fixture)
        {
            _repository = new OrderRepository(Context);
        }

        [Fact]
        public async Task AddThenGetById_LoadsUserItemsAndProducts()
        {
            var user = new User { Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            var product = new Product
            {
                ProductName = "Ball", Price = 10, Description = "ball", ImageName = "ball.jpg",
                Category = new Category { CategoryName = "Toys" }
            };
            await SaveAndForget(user, product);

            Order added = await _repository.Add(new Order
            {
                UserId = user.Id, TotalSum = 20, OrderItems = [new OrderItem { ProductId = product.Id, Quantity = 2 }]
            });
            Context.ChangeTracker.Clear();
            Order? order = await _repository.GetById(added.Id);

            Assert.NotNull(order);
            Assert.Equal("Dana", order.User?.FirstName);
            OrderItem item = Assert.Single(order.OrderItems);
            Assert.Equal(2, item.Quantity);
            Assert.Equal("Ball", item.Product?.ProductName);
        }

        [Fact]
        public async Task Add_UnknownUser_Throws()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.Add(new Order { UserId = -1, TotalSum = 20 }));
        }

        [Fact]
        public async Task Add_UnknownProduct_SavesNothing()
        {
            var user = new User { Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            await SaveAndForget(user);
            var order = new Order { UserId = user.Id, TotalSum = 20, OrderItems = [new OrderItem { ProductId = -1, Quantity = 1 }] };

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.Add(order));

            Context.ChangeTracker.Clear();
            Assert.Empty(await Context.Orders.ToListAsync());
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Assert.Null(await _repository.GetById(-1));
        }
    }
}
