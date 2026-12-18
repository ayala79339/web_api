using Entities;
using Repositories;

namespace Tests.IntegrationTests
{
    public class UserRepositoryIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly AppDbContext _dbContext;
        private readonly UserRepository _userRepository;

        public UserRepositoryIntegrationTests(DatabaseFixture databaseFixture)
        {
            _dbContext = databaseFixture.Context;
            _userRepository = new UserRepository(_dbContext);
        }

        [Fact]
        public async Task GetByEmail_ExistingEmail_ReturnsUser()
        {
            // Arrange
            var user = new User { Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();

            // Act
            var result = await _userRepository.GetByEmail("dana@test.com");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Dana", result.FirstName);
        }

        [Fact]
        public async Task GetByEmail_NotExistingEmail_ReturnsNull()
        {
            // Arrange
            var user = new User { Email = "avi@test.com", Password = "Xk9!vbTq22", FirstName = "Avi", LastName = "Cohen" };
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();

            // Act
            var result = await _userRepository.GetByEmail("nobody@test.com");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AddUser_NewUser_SavesUserWithNewId()
        {
            // Arrange
            var user = new User { Email = "noa@test.com", Password = "Xk9!vbTq22", FirstName = "Noa", LastName = "Levi" };

            // Act
            var result = await _userRepository.AddUser(user);
            _dbContext.ChangeTracker.Clear();

            // Assert
            Assert.NotEqual(0, result.Id);
            var saved = await _userRepository.GetById(result.Id);
            Assert.Equal("noa@test.com", saved?.Email);
        }
    }
}
