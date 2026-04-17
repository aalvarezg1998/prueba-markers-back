using FluentAssertions;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Application.UseCases;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Moq;
using Xunit;

namespace LoanSystem.Tests.UseCases;

public class ApproveLoanUseCaseTests
{
    private readonly Mock<ILoanRepository> _loanRepo = new();
    private readonly Mock<ICacheService> _cache = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private ApproveLoanUseCase Build() => new(_loanRepo.Object, _cache.Object, _uow.Object);

    [Fact]
    public async Task ExecuteAsync_WhenLoanNotFound_ReturnsFailureAndRollsBack()
    {
        _loanRepo.Setup(r => r.GetByIdWithUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Loan?)null);

        var result = await Build().ExecuteAsync(Guid.NewGuid(), Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("not found");
        _uow.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithPendingLoan_CommitsAndInvalidatesCache()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);
        var loan = Loan.Create(user.Id, 10_000m, 24, "Proposito valido de prueba");
        typeof(Loan).GetProperty(nameof(Loan.User))!.SetValue(loan, user);

        _loanRepo.Setup(r => r.GetByIdWithUserAsync(loan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        var result = await Build().ExecuteAsync(loan.Id, Guid.NewGuid());

        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(LoanStatus.Approved.ToString());
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _cache.Verify(c => c.RemoveAsync($"user-loans-{loan.UserId}", It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(c => c.RemoveAsync("all-loans", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenLoanAlreadyApproved_RollsBack()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);
        var loan = Loan.Create(user.Id, 10_000m, 24, "Proposito valido de prueba");
        typeof(Loan).GetProperty(nameof(Loan.User))!.SetValue(loan, user);
        loan.Approve(Guid.NewGuid());

        _loanRepo.Setup(r => r.GetByIdWithUserAsync(loan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        var result = await Build().ExecuteAsync(loan.Id, Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        _uow.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
