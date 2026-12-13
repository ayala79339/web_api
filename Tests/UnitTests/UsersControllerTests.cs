using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class UsersControllerTests
    {
        private static readonly UserDTORequest SignUpRequest = new("dana@test.com", "Xk9!vbTq22", "Dana", "Levi");

        private readonly Mock<IUserService> _userService = new();
        private readonly Mock<IPasswordService> _passwordService = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _controller = new UsersController(_userService.Object, _passwordService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsUser()
        {
            _userService.Setup(s => s.GetUserById(1)).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _controller.Get(1);

            Assert.Equal(new UserDTOResponse(1, "dana@test.com", "Dana", "Levi"), result.Value);
        }

        [Fact]
        public async Task Get_UnknownId_ReturnsNotFound()
        {
            _userService.Setup(s => s.GetUserById(99)).ReturnsAsync((User?)null);

            ActionResult<UserDTOResponse> result = await _controller.Get(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task SignUp_ValidUser_ReturnsCreatedWithNewId()
        {
            SetUpPasswordStrength(1);
            _userService.Setup(s => s.AddUser(It.Is<User>(u => u.Email == "dana@test.com" && u.Password == "Xk9!vbTq22")))
                .ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _controller.Post(SignUpRequest);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(1, created.RouteValues?["id"]);
            Assert.Equal(new UserDTOResponse(1, "dana@test.com", "Dana", "Levi"), created.Value);
        }

        [Fact]
        public async Task SignUp_WeakPassword_ReturnsBadRequestWithoutAdding()
        {
            SetUpPasswordStrength(0);

            ActionResult<UserDTOResponse> result = await _controller.Post(SignUpRequest);

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _userService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task SignUp_EmailTaken_ReturnsBadRequestWithoutAdding()
        {
            SetUpPasswordStrength(4);
            _userService.Setup(s => s.IsEmailTaken("dana@test.com")).ReturnsAsync(true);

            ActionResult<UserDTOResponse> result = await _controller.Post(SignUpRequest);

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _userService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Login_CorrectPassword_ReturnsUser()
        {
            ActionResult<UserDTOResponse> result = await LogIn("Xk9!vbTq22", CreateUser());

            Assert.Equal(1, result.Value?.Id);
        }

        [Theory]
        [InlineData("wrong")]
        [InlineData("xk9!VBtQ22")]
        public async Task Login_WrongPassword_ReturnsNoContentWithoutUser(string password)
        {
            ActionResult<UserDTOResponse> result = await LogIn(password, CreateUser());

            Assert.IsType<NoContentResult>(result.Result);
            Assert.Null(result.Value);
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNotFound()
        {
            ActionResult<UserDTOResponse> result = await LogIn("Xk9!vbTq22", null);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Put_UpdatesUserWithIdFromRoute()
        {
            await _controller.Put(7, SignUpRequest);

            _userService.Verify(s => s.UpdateUser(7, It.Is<User>(u => u.FirstName == "Dana")), Times.Once);
        }

        private void SetUpPasswordStrength(int strength)
        {
            _passwordService.Setup(s => s.GetStrength(It.IsAny<string>())).Returns(strength);
        }

        private Task<ActionResult<UserDTOResponse>> LogIn(string password, User? userInDatabase)
        {
            var login = new UserLog { Email = "dana@test.com", Password = password };
            _userService.Setup(s => s.Login(login)).ReturnsAsync(userInDatabase);
            return _controller.Post(login);
        }

        private static User CreateUser()
        {
            return new User { Id = 1, Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
        }
    }
}
