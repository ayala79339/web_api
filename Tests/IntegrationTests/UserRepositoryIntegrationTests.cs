using Microsoft.EntityFrameworkCore;
using Entities;
using Repositories;

namespace Tests.IntegrationTests
{
    public class UserRepositoryIntegrationTests : DatabaseTest
    {
        private readonly UserRepository _repository;

        public UserRepositoryIntegrationTests(DatabaseFixture fixture) : base(fixture)
        {
            _repository = new UserRepository(Context);
        }

        [Fact]
        public async Task AddUser_SavesUserWithNewId()
        {
            User added = await _repository.AddUser(CreateUser());
            Context.ChangeTracker.Clear();

            User? saved = await _repository.GetById(added.Id);

            Assert.True(added.Id > 0);
            Assert.Equal("dana@test.com", saved?.Email);
        }

        [Fact]
        public async Task GetByEmail_ExistingEmail_ReturnsUser()
        {
            await SaveAndForget(CreateUser());

            User? user = await _repository.GetByEmail("dana@test.com");

            Assert.Equal("Dana", user?.FirstName);
        }

        [Fact]
        public async Task Update_ChangesSavedUser()
        {
            User user = CreateUser();
            await SaveAndForget(user);
            User changedUser = CreateUser();
            changedUser.FirstName = "Noa";

            await _repository.Update(user.Id, changedUser);
            Context.ChangeTracker.Clear();

            User? saved = await _repository.GetById(user.Id);
            Assert.Equal("Noa", saved?.FirstName);
        }

        [Fact]
        public async Task IsEmailTaken_ReturnsTrueOnlyForSavedEmail()
        {
            await SaveAndForget(CreateUser());

            Assert.True(await _repository.IsEmailTaken("dana@test.com"));
            Assert.False(await _repository.IsEmailTaken("nobody@test.com"));
        }

        [Fact]
        public async Task GetByEmail_DifferentCase_ReturnsUser()
        {
            await SaveAndForget(CreateUser());

            Assert.NotNull(await _repository.GetByEmail("DANA@TEST.COM"));
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Assert.Null(await _repository.GetById(-1));
        }

        [Fact]
        public async Task Update_UnknownId_Throws()
        {
            await SaveAndForget(CreateUser());

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _repository.Update(int.MaxValue, CreateUser()));
        }

        private static User CreateUser()
        {
            return new User { Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
        }
    }
}
