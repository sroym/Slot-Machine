using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ReSlotGameTests;

public class IdentityPasswordHasherTests
{
    private const string Password = "password7777";
    private readonly IdentityPasswordHasher _hasher = new();

    [Fact]
    public void Hash_SamePasswordTwice_ShouldReturnDifferentHashes()
    {
        Assert.NotEqual(_hasher.Hash(Password), _hasher.Hash(Password));
    }

    [Fact]
    public void Hash_ShouldNotContainPassword()
    {
        Assert.DoesNotContain(Password, _hasher.Hash(Password));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(1000)]
    public void Hash_ShouldFitPasswordHashColumn(int passwordLength)
    {
        var hash = _hasher.Hash(new string('a', passwordLength));

        Assert.InRange(hash.Length, 1, 256);
    }

    [Fact]
    public void Verify_WithCorrectPassword_ShouldReturnTrue()
    {
        Assert.True(_hasher.Verify(Password, _hasher.Hash(Password)));
    }

    [Theory]
    [InlineData("wrongpassword")]
    [InlineData("Password7777")]
    [InlineData("")]
    public void Verify_WithWrongPassword_ShouldReturnFalse(string wrongPassword)
    {
        Assert.False(_hasher.Verify(wrongPassword, _hasher.Hash(Password)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-valid-hash!")]
    [InlineData("AQAAAAE=")]
    public void Verify_WithMalformedHash_ShouldReturnFalse(string malformedHash)
    {
        Assert.False(_hasher.Verify(Password, malformedHash));
    }

    [Fact]
    public void Verify_WhenRehashNeeded_ShouldReturnTrue()
    {
        var oldFormat = new PasswordHasher<object>(Options.Create(new PasswordHasherOptions
        {
            CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2
        }));
        var oldHash = oldFormat.HashPassword(new object(), Password);

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded,
            new PasswordHasher<object>().VerifyHashedPassword(new object(), oldHash, Password));
        Assert.True(_hasher.Verify(Password, oldHash));
    }
}
