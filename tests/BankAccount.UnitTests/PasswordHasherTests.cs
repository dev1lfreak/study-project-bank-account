using BankAccount.Application.Services.Application;
using Xunit;

namespace BankAccount.UnitTests;

public sealed class PasswordHasherTests
{
    [Fact]
    public void HashesAndVerifiesPassword()
    {
        var hasher = new PasswordHasher();

        string hash = hasher.HashPassword("correct-password");

        Assert.NotEqual("correct-password", hash);
        Assert.True(hasher.VerifyPassword("correct-password", hash));
        Assert.False(hasher.VerifyPassword("wrong-password", hash));
    }

    [Fact]
    public void GeneratesDifferentHashesForSamePassword()
    {
        var hasher = new PasswordHasher();

        string firstHash = hasher.HashPassword("same-password");
        string secondHash = hasher.HashPassword("same-password");

        Assert.NotEqual(firstHash, secondHash);
    }
}
