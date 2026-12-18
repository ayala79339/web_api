using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task GetUserById_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Id = 1 };
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.GetById(1)).ReturnsAsync(user);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.GetUserById(1);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task GetUserById_NotExistingId_ReturnsNull()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Id = 1 };
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.GetById(1)).ReturnsAsync(user);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.GetUserById(100);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddUser_NewUser_ReturnsUser()
        {
            // Arrange
            var user = new User { Email = "Dana@test.com", Password = "123" };
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.AddUser(user)).ReturnsAsync(user);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.AddUser(user);

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task Login_ExistingEmail_ReturnsUser()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com", Password = "Xk9!vbTq22" };
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.GetByEmail("dana@test.com")).ReturnsAsync(user);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.Login(new UserLog { Email = "dana@test.com", Password = "Xk9!vbTq22" });

            // Assert
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task Login_NotExistingEmail_ReturnsNull()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.GetByEmail("dana@test.com")).ReturnsAsync(user);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.Login(new UserLog { Email = "nobody@test.com", Password = "Xk9!vbTq22" });

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task IsEmailTaken_TakenEmail_ReturnsTrue()
        {
            // Arrange
            var mockRepository = new Mock<IUserRepository>();
            mockRepository.Setup(r => r.IsEmailTaken("dana@test.com")).ReturnsAsync(true);
            var userService = new UserService(mockRepository.Object);

            // Act
            var result = await userService.IsEmailTaken("dana@test.com");

            // Assert
            Assert.True(result);
        }
    }
}
