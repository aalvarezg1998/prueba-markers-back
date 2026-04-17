using FluentAssertions;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Application.UseCases;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Moq;
using Xunit;

namespace LoanSystem.Tests.UseCases;

public class RejectLoanUseCaseTests
{
    private readonly Mock<ILoanRepository> _loanRepo = new();
    private readonly Mock<ICacheService> _cache = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RejectLoanUseCase Build() => new(_loanRepo.Object, _cache.Object, _uow.Object);

    [Fact]
    public async Task ExecuteAsync_WithValidReason_CommitsAndSetsRejected()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);
        var loan = Loan.Create(user.Id, 10_000m, 24, "Proposito valido de prueba");
        typeof(Loan).GetProperty(nameof(Loan.User))!.SetValue(loan, user);

        _loanRepo.Setup(r => r.GetByIdWithUserAsync(loan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        var result = await Build().ExecuteAsync(loan.Id, "Historial crediticio insuficiente", Guid.NewGuid());

        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(LoanStatus.Rejected.ToString());
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithShortReason_RollsBackAndReturnsFailure()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);
        var loan = Loan.Create(user.Id, 10_000m, 24, "Proposito valido de prueba");
        typeof(Loan).GetProperty(nameof(Loan.User))!.SetValue(loan, user);

        _loanRepo.Setup(r => r.GetByIdWithUserAsync(loan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        var result = await Build().ExecuteAsync(loan.Id, "no", Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        _uow.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
