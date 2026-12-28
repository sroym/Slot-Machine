using Application.Exceptions;
using Application.Services.Register;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ReDomainAPI.Controllers;

namespace ReSlotGameTests;

public class RegisterControllerTests
{
    private readonly Mock<IRegisterService> _mockService = new();
    private readonly Mock<ILogger<RegisterController>> _mockLogger = new();

    [Fact]
    public void Register_WhenSuccess_ShouldReturn201()
    {
        _mockService.Setup(s => s.Register("Roy", "password7777")).Returns(new RegisterResponse("Roy", 1000));

        var result = Register();

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(new RegisterResponse("Roy", 1000), result.Value);
    }

    [Fact]
    public void Register_WithInvalidUsername_ShouldReturn400()
    {
        _mockService.Setup(s => s.Register("Roy", "password7777")).Throws<InvalidUsernameException>();

        var result = Register();

        Assert.Equal(400, result.StatusCode);
        Assert.StartsWith("帳號", Assert.IsType<string>(result.Value));
    }

    [Fact]
    public void Register_WithInvalidPassword_ShouldReturn400()
    {
        _mockService.Setup(s => s.Register("Roy", "password7777")).Throws<InvalidPasswordException>();

        var result = Register();

        Assert.Equal(400, result.StatusCode);
        Assert.StartsWith("密碼", Assert.IsType<string>(result.Value));
    }

    [Fact]
    public void Register_WhenUsernameExists_ShouldReturn409()
    {
        _mockService.Setup(s => s.Register("Roy", "password7777")).Throws<DuplicateUsernameException>();

        var result = Register();

        Assert.Equal(409, result.StatusCode);
        Assert.Equal("帳號已存在", result.Value);
    }

    [Fact]
    public void Register_WhenUnexpectedError_ShouldReturn500AndLogWithoutLeaking()
    {
        var error = new InvalidOperationException("internal-detail");
        _mockService.Setup(s => s.Register("Roy", "password7777")).Throws(error);

        var result = Register();

        Assert.Equal(500, result.StatusCode);
        Assert.Equal("註冊失敗，請稍後再試", result.Value);
        _mockLogger.Verify(l => l.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((state, _) => !state.ToString()!.Contains("password7777")),
            error,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    private ObjectResult Register()
    {
        var controller = new RegisterController(_mockService.Object, _mockLogger.Object);
        return Assert.IsAssignableFrom<ObjectResult>(controller.Register(
            new RegisterController.RegisterRequest { Username = "Roy", Password = "password7777" }));
    }
}
