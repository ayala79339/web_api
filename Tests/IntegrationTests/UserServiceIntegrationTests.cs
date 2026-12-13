using Entities;
using Repositories;
using Services;

namespace Tests.IntegrationTests
{
    public class UserServiceIntegrationTests : DatabaseTest
    {
        private readonly UserService _service;

        public UserServiceIntegrationTests(DatabaseFixture fixture) : base(fixture)
        {
            _service = new UserService(new UserRepository(Context));
        }

        [Fact]
        public async Task AddUserThenLogin_ReturnsSavedUser()
        {
            User added = await _service.AddUser(
                new User { Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" });
            Context.ChangeTracker.Clear();

            User? user = await _service.Login(new UserLog { Email = "dana@test.com", Password = "Xk9!vbTq22" });

            Assert.Equal(added.Id, user?.Id);
        }
    }
}
