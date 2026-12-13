using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class PasswordControllerTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(4)]
        public void CheckStrength_ReturnsScoreFromService(int score)
        {
            var passwordService = new Mock<IPasswordService>();
            passwordService.Setup(s => s.GetStrength("some password")).Returns(score);

            Assert.Equal(score, new PasswordController(passwordService.Object).CheckStrength("some password"));
        }
    }
}
