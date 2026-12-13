using Services;

namespace Tests.UnitTests
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _service = new();

        [Fact]
        public void GetStrength_EmptyPassword_ReturnsZero()
        {
            Assert.Equal(0, _service.GetStrength(""));
        }

        [Fact]
        public void GetStrength_CommonPassword_ReturnsZero()
        {
            Assert.Equal(0, _service.GetStrength("123456"));
        }

        [Fact]
        public void GetStrength_LongRandomPassword_ReturnsMaximum()
        {
            Assert.Equal(4, _service.GetStrength("gT7#qLz!92vRx$Wm"));
        }

        [Theory]
        [InlineData("password")]
        [InlineData("qwerty")]
        [InlineData("aaaaaaaa")]
        public void GetStrength_CommonOrRepeatedPassword_IsTooWeakToSignUp(string password)
        {
            Assert.Equal(0, _service.GetStrength(password));
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("סיסמה")]
        [InlineData("🔒🔑")]
        public void GetStrength_UnusualCharacters_ReturnsScoreInRange(string password)
        {
            Assert.InRange(_service.GetStrength(password), 0, 4);
        }
    }
}
