using AutoMapper;
using DTO;
using EF.Mapping;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using web_api.Controllers;

namespace Tests.UnitTests
{
    public class UsersControllerTests
    {
        [Fact]
        public async Task Login_NotExistingEmail_ReturnsNotFound()
        {
            // Arrange
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockUserService.Setup(s => s.Login(It.IsAny<UserLog>())).ReturnsAsync((User?)null);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserLog { Email = "nobody@test.com", Password = "123" });

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNoContent()
        {
            // Arrange
            var user = new User { Id = 1, Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockUserService.Setup(s => s.Login(It.IsAny<UserLog>())).ReturnsAsync(user);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserLog { Email = "dana@test.com", Password = "wrong" });

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Login_CorrectPassword_ReturnsUser()
        {
            // Arrange
            var user = new User { Id = 1, Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockUserService.Setup(s => s.Login(It.IsAny<UserLog>())).ReturnsAsync(user);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserLog { Email = "dana@test.com", Password = "Xk9!vbTq22" });

            // Assert
            Assert.Equal(new UserDTOResponse(1, "dana@test.com", "Dana", "Levi"), result.Value);
        }

        [Fact]
        public async Task SignUp_ValidUser_ReturnsCreatedUser()
        {
            // Arrange
            var savedUser = new User { Id = 1, Email = "dana@test.com", Password = "Xk9!vbTq22", FirstName = "Dana", LastName = "Levi" };
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockPasswordService.Setup(s => s.GetStrength("Xk9!vbTq22")).Returns(4);
            mockUserService.Setup(s => s.IsEmailTaken("dana@test.com")).ReturnsAsync(false);
            mockUserService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(savedUser);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserDTORequest("dana@test.com", "Xk9!vbTq22", "Dana", "Levi"));

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(new UserDTOResponse(1, "dana@test.com", "Dana", "Levi"), created.Value);
        }

        [Fact]
        public async Task SignUp_WeakPassword_ReturnsBadRequestWithoutAdding()
        {
            // Arrange
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockPasswordService.Setup(s => s.GetStrength("123")).Returns(0);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserDTORequest("dana@test.com", "123", "Dana", "Levi"));

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            mockUserService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task SignUp_EmailTaken_ReturnsBadRequestWithoutAdding()
        {
            // Arrange
            var mockUserService = new Mock<IUserService>();
            var mockPasswordService = new Mock<IPasswordService>();
            mockPasswordService.Setup(s => s.GetStrength("Xk9!vbTq22")).Returns(4);
            mockUserService.Setup(s => s.IsEmailTaken("dana@test.com")).ReturnsAsync(true);
            var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
            var controller = new UsersController(mockUserService.Object, mockPasswordService.Object, mapper);

            // Act
            var result = await controller.Post(new UserDTORequest("dana@test.com", "Xk9!vbTq22", "Dana", "Levi"));

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            mockUserService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
        }
    }
}
