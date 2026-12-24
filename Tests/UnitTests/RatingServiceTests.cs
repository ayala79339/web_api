using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.UnitTests
{
    public class RatingServiceTests
    {
        [Fact]
        public async Task AddRating_NewRating_SavesItInRepository()
        {
            // Arrange
            var rating = new Rating { Host = "localhost", Method = "GET", Path = "/api/products" };
            var mockRepository = new Mock<IRatingRepository>();
            var ratingService = new RatingService(mockRepository.Object);

            // Act
            await ratingService.AddRating(rating);

            // Assert
            mockRepository.Verify(r => r.AddRating(rating), Times.Once);
        }
    }
}
