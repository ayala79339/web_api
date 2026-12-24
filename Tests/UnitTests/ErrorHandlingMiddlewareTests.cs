using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using web_api.Middlewares;

namespace Tests.UnitTests
{
    public class ErrorHandlingMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_NextThrows_LogsErrorAndReturns500WithoutDetails()
        {
            // Arrange
            var exception = new InvalidOperationException("secret details");
            var mockLogger = new Mock<ILogger<ErrorHandlingMiddleware>>();
            var middleware = new ErrorHandlingMiddleware(_ => throw exception, mockLogger.Object);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.Body.Position = 0;
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);
            Assert.DoesNotContain("secret details", body);
            mockLogger.Verify(l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_NextSucceeds_LeavesResponseUnchanged()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ErrorHandlingMiddleware>>();
            var middleware = new ErrorHandlingMiddleware(
                context => { context.Response.StatusCode = StatusCodes.Status201Created; return Task.CompletedTask; },
                mockLogger.Object);
            var httpContext = new DefaultHttpContext();

            // Act
            await middleware.InvokeAsync(httpContext);

            // Assert
            Assert.Equal(StatusCodes.Status201Created, httpContext.Response.StatusCode);
            Assert.Empty(mockLogger.Invocations);
        }
    }
}
