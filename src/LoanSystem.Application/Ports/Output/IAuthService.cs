namespace LoanSystem.Application.Ports.Output;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
    string GenerateToken(Guid userId, string email, string role);
}
