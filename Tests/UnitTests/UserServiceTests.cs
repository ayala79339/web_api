using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repository = new();
        private readonly UserService _service;

        public UserServiceTests()
        {
            _service = new UserService(_repository.Object);
        }

        [Fact]
        public async Task Login_KnownEmail_ReturnsUser()
        {
            var user = new User { Id = 1, Email = "dana@test.com" };
            _repository.Setup(r => r.GetByEmail("dana@test.com")).ReturnsAsync(user);

            User? result = await _service.Login(new UserLog { Email = "dana@test.com", Password = "any" });

            Assert.Same(user, result);
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            _repository.Setup(r => r.GetByEmail(It.IsAny<string>())).ReturnsAsync((User?)null);

            User? result = await _service.Login(new UserLog { Email = "nobody@test.com", Password = "any" });

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserById_ExistingId_ReturnsUser()
        {
            var user = new User { Id = 7 };
            _repository.Setup(r => r.GetById(7)).ReturnsAsync(user);

            Assert.Same(user, await _service.GetUserById(7));
        }

        [Fact]
        public async Task GetUserById_UnknownId_ReturnsNull()
        {
            _repository.Setup(r => r.GetById(It.IsAny<int>())).ReturnsAsync((User?)null);

            Assert.Null(await _service.GetUserById(99));
        }

        [Fact]
        public async Task AddUser_ReturnsUserFromRepository()
        {
            var newUser = new User { Email = "dana@test.com" };
            var savedUser = new User { Id = 1, Email = "dana@test.com" };
            _repository.Setup(r => r.AddUser(newUser)).ReturnsAsync(savedUser);

            Assert.Same(savedUser, await _service.AddUser(newUser));
        }

        [Fact]
        public async Task UpdateUser_PassesIdAndUserToRepository()
        {
            var user = new User { FirstName = "Dana" };

            await _service.UpdateUser(3, user);

            _repository.Verify(r => r.Update(3, user), Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsEmailTaken_ReturnsRepositoryAnswer(bool isTaken)
        {
            _repository.Setup(r => r.IsEmailTaken("dana@test.com")).ReturnsAsync(isTaken);

            Assert.Equal(isTaken, await _service.IsEmailTaken("dana@test.com"));
        }

        [Fact]
        public async Task AddUser_RepositoryFails_ErrorIsNotHidden()
        {
            _repository.Setup(r => r.AddUser(It.IsAny<User>())).ThrowsAsync(new TimeoutException());

            await Assert.ThrowsAsync<TimeoutException>(() => _service.AddUser(new User()));
        }
    }
}
