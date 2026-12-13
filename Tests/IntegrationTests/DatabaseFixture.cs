using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Tests.IntegrationTests
{
    public class DatabaseFixture : IAsyncLifetime
    {
        // The database is deleted on every run, so never point this at a real one.
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=shop_proj_tests;Trusted_Connection=True;TrustServerCertificate=True;";

        public async Task InitializeAsync()
        {
            await using AppDbContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await using AppDbContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }

        public AppDbContext CreateContext()
        {
            return new AppDbContext(
                new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);
        }
    }
}
