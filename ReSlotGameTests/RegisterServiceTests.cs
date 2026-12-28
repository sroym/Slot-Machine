using Application.Exceptions;
using Application.Services.Register;
using Domain;
using Domain.Gateway;
using Infrastructure;
using Moq;

namespace ReSlotGameTests;

public class RegisterServiceTests
{
    private readonly Mock<UserRepositoryGateway> _mockRepo = new();
    private readonly IdentityPasswordHasher _hasher = new();
    private readonly RegisterService _service;

    public RegisterServiceTests()
    {
        _service = new RegisterService(_mockRepo.Object, _hasher);
    }

    [Fact]
    public void Register_ShouldReturnNameAndInitialBalance()
    {
        Assert.Equal(new RegisterResponse("Roy", 1000), _service.Register("Roy", "password7777"));
    }

    [Fact]
    public void Register_ShouldStoreHashAndInitialBalance()
    {
        string? storedHash = null;
        _mockRepo.Setup(r => r.AddUser("Roy", It.IsAny<string>(), 1000))
            .Callback((string _, string hash, int _) => storedHash = hash);

        _service.Register("Roy", "password7777");

        Assert.NotNull(storedHash);
        Assert.DoesNotContain("password7777", storedHash);
        Assert.True(_hasher.Verify("password7777", storedHash));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("abcdefghij0123456789")]
    [InlineData("Roy_01")]
    [InlineData("___")]
    public void Register_WithValidUsername_ShouldKeepOriginalText(string username)
    {
        _service.Register(username, "password7777");

        _mockRepo.Verify(r => r.AddUser(username, It.IsAny<string>(), 1000), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("abcdefghij0123456789x")]
    [InlineData("老虎機玩家")]
    [InlineData("Roy 01")]
    [InlineData(" Roy")]
    [InlineData("Roy ")]
    [InlineData("Roy-01")]
    [InlineData("Roy@01")]
    [InlineData("Roy１２３")]
    [InlineData("Røy")]
    [InlineData("Roy\n")]
    public void Register_WithInvalidUsername_ShouldThrow(string? username)
    {
        Assert.Throws<InvalidUsernameException>(() => _service.Register(username, "password7777"));
        VerifyNothingStored();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]
    public void Register_WithInvalidPassword_ShouldThrow(string? password)
    {
        Assert.Throws<InvalidPasswordException>(() => _service.Register("Roy", password));
        VerifyNothingStored();
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("  密碼有空白  ")]
    public void Register_WithValidPassword_ShouldHashOriginalText(string password)
    {
        _service.Register("Roy", password);

        _mockRepo.Verify(r => r.AddUser("Roy", It.Is<string>(h => _hasher.Verify(password, h)), 1000), Times.Once);
    }

    [Fact]
    public void Register_WhenUsernameExists_ShouldThrow()
    {
        _mockRepo.Setup(r => r.AddUser("Roy", It.IsAny<string>(), 1000)).Throws<DuplicateUsernameException>();

        Assert.Throws<DuplicateUsernameException>(() => _service.Register("Roy", "password7777"));
    }

    private void VerifyNothingStored()
    {
        _mockRepo.Verify(r => r.AddUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }
}
