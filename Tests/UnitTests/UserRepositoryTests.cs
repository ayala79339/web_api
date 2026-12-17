using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task GetByEmail_ExistingEmail_ReturnsTheCorrectUser()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var user2 = new User { FirstName = "Avi", Email = "avi@test.com" };
            var users = new List<User> { user, user2 };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.GetByEmail("avi@test.com");

            // Assert
            Assert.Equal(user2, result);
        } 

        [Fact]
        public async Task GetByEmail_NotExistingEmail_ReturnsNull()
        {
            // Arrange             
            var users = new List<User>();         
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.GetByEmail("dana@test.com");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmail_SendEmptyEmail_ReturnsNull() 
        {
            // Arrange           
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var users = new List<User> { user };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.GetByEmail("");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsTheCorrectUser()
        {
            // Arrange
            var user = new User { Id = 1, FirstName = "Dana" };
            var user2 = new User { Id = 2, FirstName = "Avi" };
            var users = new List<User> { user, user2 };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.GetById(2);

            // Assert
            Assert.Equal(user2, result);
        }

        [Fact]
        public async Task GetById_NotExistingId_ReturnsNull()
        {
            // Arrange
            var user = new User { Id = 1, FirstName = "Dana" };
            var users = new List<User> { user };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.GetById(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task IsEmailTaken_ExistingEmail_ReturnsTrue()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var users = new List<User> { user };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.IsEmailTaken("dana@test.com");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailTaken_NotExistingEmail_ReturnsFalse()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var users = new List<User> { user };
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.IsEmailTaken("nobody@test.com");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task AddUser_NewUser_AddsAndSavesUser()
        {
            // Arrange
            var user = new User { FirstName = "Dana", Email = "dana@test.com" };
            var users = new List<User>();
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            var result = await userRepository.AddUser(user);

            // Assert
            Assert.Equal(user, result);
            mockContext.Verify(c => c.Users.AddAsync(user, It.IsAny<CancellationToken>()), Times.Once);
            mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Update_ExistingUser_SetsIdAndSavesUser()
        {
            // Arrange
            var user = new User { FirstName = "Noa", Email = "dana@test.com" };
            var users = new List<User>();
            var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            mockContext.Setup(c => c.Users).ReturnsDbSet(users);
            var userRepository = new UserRepository(mockContext.Object);

            // Act
            await userRepository.Update(1, user);

            // Assert
            Assert.Equal(1, user.Id);
            mockContext.Verify(c => c.Users.Update(user), Times.Once);
            mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
