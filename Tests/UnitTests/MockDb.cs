using Microsoft.EntityFrameworkCore;
using Moq;
using Repositories;

namespace Tests.UnitTests
{
    internal static class MockDb
    {
        public static Mock<AppDbContext> Create()
        {
            return new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
        }
    }
}
