using FluentAssertions;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using LoanSystem.Domain.Exceptions;
using Xunit;

namespace LoanSystem.Tests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ReturnsUser()
    {
        var user = User.Create("test@test.com", "hash", "Full Name", UserRole.User);

        user.Email.Should().Be("test@test.com");
        user.Role.Should().Be(UserRole.User);
        user.IsAdmin().Should().BeFalse();
    }

    [Fact]
    public void Create_NormalizesEmailToLowercase()
    {
        var user = User.Create("MIXED@Test.COM", "hash", "Name Demo", UserRole.User);

        user.Email.Should().Be("mixed@test.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    public void Create_WithInvalidEmail_Throws(string email)
    {
        var action = () => User.Create(email, "hash", "Name Demo", UserRole.User);
        action.Should().Throw<ValidationException>();
    }

    [Fact]
    public void IsAdmin_ForAdminRole_ReturnsTrue()
    {
        var admin = User.Create("admin@test.com", "hash", "Admin", UserRole.Admin);

        admin.IsAdmin().Should().BeTrue();
    }

    [Fact]
    public void CanRequestLoan_AdminRole_ReturnsFalse()
    {
        var admin = User.Create("admin@test.com", "hash", "Admin", UserRole.Admin);

        admin.CanRequestLoan().Should().BeFalse();
    }

    [Fact]
    public void CanRequestLoan_RegularUserWithFewerThan3Pending_ReturnsTrue()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);

        user.CanRequestLoan().Should().BeTrue();
    }

    [Fact]
    public void CanRequestLoan_UserWith3PendingLoans_ReturnsFalse()
    {
        var user = User.Create("u@test.com", "hash", "User", UserRole.User);
        for (var i = 0; i < 3; i++)
        {
            var loan = Loan.Create(user.Id, 10_000m, 12, "Proposito valido de prueba");
            user.AddLoan(loan);
        }

        user.CanRequestLoan().Should().BeFalse();
    }
}
