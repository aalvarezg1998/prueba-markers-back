using LoanSystem.Domain.Enums;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Domain.Entities;

/// <summary>
/// Entidad de dominio: Usuario del sistema
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    // Navegación: Un usuario puede tener múltiples préstamos
    private readonly List<Loan> _loans = new();
    public IReadOnlyCollection<Loan> Loans => _loans.AsReadOnly();

    // Constructor privado para EF Core
    private User() { }

    // Factory method para crear un nuevo usuario
    public static User Create(string email, string passwordHash, string fullName, UserRole role)
    {
        ValidateEmail(email);
        ValidatePasswordHash(passwordHash);
        ValidateFullName(fullName);

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant().Trim(),
            PasswordHash = passwordHash,
            FullName = fullName.Trim(),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Métodos de negocio
    public void UpdateProfile(string fullName)
    {
        ValidateFullName(fullName);
        FullName = fullName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string newPasswordHash)
    {
        ValidatePasswordHash(newPasswordHash);
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsAdmin() => Role == UserRole.Admin;

    public bool CanRequestLoan()
    {
        // Regla de negocio: Solo usuarios regulares pueden solicitar préstamos
        if (Role != UserRole.User)
        {
            return false;
        }

        // Regla de negocio: No puede tener más de 3 préstamos pendientes
        var pendingLoans = _loans.Count(l => l.Status == LoanStatus.Pending);
        return pendingLoans < 3;
    }

    public void AddLoan(Loan loan)
    {
        if (loan.UserId != Id)
        {
            throw new BusinessRuleException("Loan does not belong to this user.");
        }

        _loans.Add(loan);
    }

    // Validaciones privadas
    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException("Email is required.");
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            throw new ValidationException("Email format is invalid.");
        }

        if (email.Length > 255)
        {
            throw new ValidationException("Email cannot exceed 255 characters.");
        }
    }

    private static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ValidationException("Password hash is required.");
        }
    }

    private static void ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ValidationException("Full name is required.");
        }

        if (fullName.Length < 2)
        {
            throw new ValidationException("Full name must be at least 2 characters.");
        }

        if (fullName.Length > 200)
        {
            throw new ValidationException("Full name cannot exceed 200 characters.");
        }
    }
}
