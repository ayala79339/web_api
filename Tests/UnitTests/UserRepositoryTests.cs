using Microsoft.EntityFrameworkCore;
using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.UnitTests
{
    public class UserRepositoryTests
    {
        private readonly Mock<AppDbContext> _context = MockDb.Create();
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            _context.Setup(c => c.Users).ReturnsDbSet(
            [
                new User { Id = 1, Email = "dana@test.com" },
                new User { Id = 2, Email = "noa@test.com" }
            ]);
            _repository = new UserRepository(_context.Object);
        }

        [Fact]
        public async Task GetByEmail_ExistingEmail_ReturnsMatchingUser()
        {
            User? user = await _repository.GetByEmail("noa@test.com");

            Assert.Equal(2, user?.Id);
        }

        [Fact]
        public async Task GetByEmail_UnknownEmail_ReturnsNull()
        {
            Assert.Null(await _repository.GetByEmail("nobody@test.com"));
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsMatchingUser()
        {
            User? user = await _repository.GetById(2);

            Assert.Equal("noa@test.com", user?.Email);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Assert.Null(await _repository.GetById(99));
        }

        [Theory]
        [InlineData("dana@test.com", true)]
        [InlineData("nobody@test.com", false)]
        public async Task IsEmailTaken_ChecksExistingUsers(string email, bool expected)
        {
            Assert.Equal(expected, await _repository.IsEmailTaken(email));
        }

        [Fact]
        public async Task AddUser_AddsAndSavesUser()
        {
            var user = new User { Email = "new@test.com" };

            User result = await _repository.AddUser(user);

            Assert.Same(user, result);
            _context.Verify(c => c.Users.AddAsync(user, It.IsAny<CancellationToken>()), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Update_SetsIdAndSavesUser()
        {
            var user = new User { Email = "dana@test.com" };

            await _repository.Update(1, user);

            Assert.Equal(1, user.Id);
            _context.Verify(c => c.Users.Update(user), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddUser_SaveFails_ErrorIsNotHidden()
        {
            _context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddUser(new User()));
        }
    }
}
