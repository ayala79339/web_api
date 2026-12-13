using Repositories;

namespace Tests.IntegrationTests
{
    // Each test runs in a transaction that is never committed, so tests do not affect each other.
    [Collection(DatabaseCollection.Name)]
    public abstract class DatabaseTest : IAsyncLifetime
    {
        protected AppDbContext Context { get; }

        protected DatabaseTest(DatabaseFixture fixture)
        {
            Context = fixture.CreateContext();
        }

        public async Task InitializeAsync()
        {
            await Context.Database.BeginTransactionAsync();
        }

        public async Task DisposeAsync()
        {
            await Context.DisposeAsync();
        }

        // Forgets the saved objects, so that the next query really reads from the database.
        protected async Task SaveAndForget(params object[] entities)
        {
            Context.AddRange(entities);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }
    }
}
