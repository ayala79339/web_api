using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Services;
using web_api.Middlewares;

namespace Tests.UnitTests
{
    public class RatingMiddlewareTests
    {
        [Fact]
        public async Task Invoke_Request_SavesItsDetailsAndCallsNext()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.Host = new HostString("localhost", 7286);
            context.Request.Method = "GET";
            context.Request.Path = "/api/products";
            context.Request.QueryString = new QueryString("?page=2");
            context.Request.Headers.Referer = "https://localhost:7286/login.html";
            context.Request.Headers.UserAgent = "test-agent";
            var mockService = new Mock<IRatingService>();
            var isNextCalled = false;
            var middleware = new RatingMiddleware(
                _ => { isNextCalled = true; return Task.CompletedTask; },
                new Mock<ILogger<RatingMiddleware>>().Object);

            // Act
            await middleware.Invoke(context, mockService.Object);

            // Assert
            mockService.Verify(s => s.AddRating(It.Is<Rating>(rating =>
                rating.Host == "localhost:7286" &&
                rating.Method == "GET" &&
                rating.Path == "/api/products" &&
                rating.Referer == "https://localhost:7286/login.html" &&
                rating.UserAgent == "test-agent" &&
                rating.RecordDate != null)), Times.Once);
            Assert.True(isNextCalled);
        }

        [Fact]
        public async Task Invoke_LongValues_SavesThemCutToColumnLength()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.Host = new HostString(new string('h', 51));
            context.Request.Path = "/" + new string('p', 50);
            context.Request.Headers.Referer = new string('r', 101);
            var mockService = new Mock<IRatingService>();
            var middleware = new RatingMiddleware(
                _ => Task.CompletedTask,
                new Mock<ILogger<RatingMiddleware>>().Object);

            // Act
            await middleware.Invoke(context, mockService.Object);

            // Assert
            mockService.Verify(s => s.AddRating(It.Is<Rating>(rating =>
                rating.Host == new string('h', 50) &&
                rating.Path == "/" + new string('p', 49) &&
                rating.Referer == new string('r', 100))), Times.Once);
        }

        [Fact]
        public async Task Invoke_SavingFails_StillCallsNext()
        {
            // Arrange
            var mockService = new Mock<IRatingService>();
            mockService.Setup(s => s.AddRating(It.IsAny<Rating>())).ThrowsAsync(new InvalidOperationException());
            var isNextCalled = false;
            var middleware = new RatingMiddleware(
                _ => { isNextCalled = true; return Task.CompletedTask; },
                new Mock<ILogger<RatingMiddleware>>().Object);

            // Act
            await middleware.Invoke(new DefaultHttpContext(), mockService.Object);

            // Assert
            Assert.True(isNextCalled);
        }
    }
}
