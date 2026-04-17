using FluentAssertions;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using LoanSystem.Domain.Exceptions;
using Xunit;

namespace LoanSystem.Tests.Domain;

public class LoanTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private const string ValidPurpose = "Reforma integral del apartamento familiar";

    [Fact]
    public void Create_WithValidData_ReturnsPendingLoan()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);

        loan.Status.Should().Be(LoanStatus.Pending);
        loan.UserId.Should().Be(UserId);
        loan.Amount.Should().Be(10_000m);
        loan.TermMonths.Should().Be(24);
        loan.ProcessedAt.Should().BeNull();
        loan.ProcessedByUserId.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(999)]
    [InlineData(1_000_001)]
    public void Create_WithInvalidAmount_Throws(decimal amount)
    {
        var action = () => Loan.Create(UserId, amount, 24, ValidPurpose);
        action.Should().Throw<ValidationException>();
    }

    [Theory]
    [InlineData(5)]
    [InlineData(361)]
    public void Create_WithInvalidTerm_Throws(int term)
    {
        var action = () => Loan.Create(UserId, 10_000m, term, ValidPurpose);
        action.Should().Throw<ValidationException>();
    }

    [Fact]
    public void Create_WithShortPurpose_Throws()
    {
        var action = () => Loan.Create(UserId, 10_000m, 24, "corto");
        action.Should().Throw<ValidationException>();
    }

    [Fact]
    public void Approve_PendingLoan_SetsApprovedStatus()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);
        var adminId = Guid.NewGuid();

        loan.Approve(adminId);

        loan.Status.Should().Be(LoanStatus.Approved);
        loan.ProcessedByUserId.Should().Be(adminId);
        loan.ProcessedAt.Should().NotBeNull();
        loan.RejectionReason.Should().BeNull();
    }

    [Fact]
    public void Approve_AlreadyProcessedLoan_Throws()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);
        loan.Approve(Guid.NewGuid());

        var action = () => loan.Approve(Guid.NewGuid());
        action.Should().Throw<BusinessRuleException>();
    }

    [Fact]
    public void Reject_PendingLoan_SetsRejectedStatusAndReason()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);
        var adminId = Guid.NewGuid();

        loan.Reject(adminId, "Historial crediticio insuficiente para este monto");

        loan.Status.Should().Be(LoanStatus.Rejected);
        loan.ProcessedByUserId.Should().Be(adminId);
        loan.RejectionReason.Should().StartWith("Historial");
    }

    [Fact]
    public void Reject_WithShortReason_Throws()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);

        var action = () => loan.Reject(Guid.NewGuid(), "no");
        action.Should().Throw<ValidationException>();
    }

    [Fact]
    public void Reject_AlreadyApprovedLoan_Throws()
    {
        var loan = Loan.Create(UserId, 10_000m, 24, ValidPurpose);
        loan.Approve(Guid.NewGuid());

        var action = () => loan.Reject(Guid.NewGuid(), "Motivo válido suficiente");
        action.Should().Throw<BusinessRuleException>();
    }

    [Fact]
    public void CalculateMonthlyPayment_ReturnsPositiveAmount()
    {
        var loan = Loan.Create(UserId, 12_000m, 12, ValidPurpose);

        var payment = loan.CalculateMonthlyPayment();

        payment.Should().BeGreaterThan(0);
        payment.Should().BeGreaterThan(1_000m); // Con interés debe superar el pago sin interés
    }
}
