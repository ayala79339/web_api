using Services;

namespace Tests.UnitTests
{
    public class PasswordServiceTests
    {
        [Fact]
        public void GetStrength_EmptyPassword_ReturnsZero()
        {
            var service = new PasswordService();

            int result = service.GetStrength("");

            Assert.Equal(0, result);
        }

        [Fact]
        public void GetStrength_CommonPassword_ReturnsZero()
        {
            var service = new PasswordService();

            int result = service.GetStrength("1234");

            Assert.Equal(0, result);
        }

        [Fact]
        public void GetStrength_StrongPassword_Returns4()
        {
            var service = new PasswordService();

            int result = service.GetStrength("gT7#qLz!92vRx$Wm");

            Assert.Equal(4, result);
        }
    }
}
