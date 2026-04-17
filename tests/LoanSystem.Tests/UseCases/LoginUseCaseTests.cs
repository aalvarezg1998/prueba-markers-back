using FluentAssertions;
using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Application.UseCases;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Moq;
using Xunit;

namespace LoanSystem.Tests.UseCases;

public class LoginUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IAuthService> _auth = new();

    private LoginUseCase Build() => new(_userRepo.Object, _auth.Object);

    [Fact]
    public async Task ExecuteAsync_WithUnknownEmail_ReturnsGenericFailure()
    {
        _userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await Build().ExecuteAsync(new LoginRequest("nope@test.com", "123"));

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Invalid email or password.");
    }

    [Fact]
    public async Task ExecuteAsync_WithWrongPassword_ReturnsGenericFailure()
    {
        var user = User.Create("u@test.com", "hashed", "User", UserRole.User);
        _userRepo.Setup(r => r.GetByEmailAsync("u@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _auth.Setup(a => a.VerifyPassword("bad", "hashed")).Returns(false);

        var result = await Build().ExecuteAsync(new LoginRequest("u@test.com", "bad"));

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Invalid email or password.");
    }

    [Fact]
    public async Task ExecuteAsync_WithCorrectCredentials_ReturnsTokenAndRole()
    {
        var user = User.Create("admin@test.com", "hashed", "Admin", UserRole.Admin);
        _userRepo.Setup(r => r.GetByEmailAsync("admin@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _auth.Setup(a => a.VerifyPassword("123", "hashed")).Returns(true);
        _auth.Setup(a => a.GenerateToken(user.Id, user.Email, UserRole.Admin.ToString()))
            .Returns("fake-jwt-token");

        var result = await Build().ExecuteAsync(new LoginRequest("admin@test.com", "123"));

        result.IsSuccess.Should().BeTrue();
        result.Data!.Token.Should().Be("fake-jwt-token");
        result.Data.Role.Should().Be("Admin");
    }
}
