using FluentAssertions;
using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Application.UseCases;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Moq;
using Xunit;

namespace LoanSystem.Tests.UseCases;

public class RequestLoanUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<ILoanRepository> _loanRepo = new();
    private readonly Mock<ICacheService> _cache = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RequestLoanUseCase Build() => new(_userRepo.Object, _loanRepo.Object, _cache.Object, _uow.Object);

    [Fact]
    public async Task ExecuteAsync_WhenUserNotFound_ReturnsFailure()
    {
        _userRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await Build().ExecuteAsync(
            Guid.NewGuid(),
            new RequestLoanRequest(10_000m, 24, "Proposito valido de prueba"));

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_WithValidData_CreatesPendingLoanAndInvalidatesCache()
    {
        var user = User.Create("u@test.com", "hash", "User Demo", UserRole.User);
        _userRepo.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var request = new RequestLoanRequest(10_000m, 24, "Proposito valido de prueba");

        var result = await Build().ExecuteAsync(user.Id, request);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(LoanStatus.Pending.ToString());
        _loanRepo.Verify(r => r.AddAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(c => c.RemoveAsync($"user-loans-{user.Id}", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserIsAdmin_ReturnsFailure()
    {
        var admin = User.Create("a@test.com", "hash", "Admin", UserRole.Admin);
        _userRepo.Setup(r => r.GetByIdAsync(admin.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(admin);

        var result = await Build().ExecuteAsync(
            admin.Id,
            new RequestLoanRequest(10_000m, 24, "Proposito valido de prueba"));

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("cannot request a loan");
    }
}
