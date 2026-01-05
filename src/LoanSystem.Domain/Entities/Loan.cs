using LoanSystem.Domain.Enums;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Domain.Entities;

/// <summary>
/// Entidad de dominio: Préstamo bancario
/// </summary>
public class Loan
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public int TermMonths { get; private set; }
    public string Purpose { get; private set; } = string.Empty;
    public LoanStatus Status { get; private set; }
    public DateTime RequestedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public Guid? ProcessedByUserId { get; private set; }
    public string? RejectionReason { get; private set; }
    
    // Navegación
    public User User { get; private set; } = null!;
    public User? ProcessedByUser { get; private set; }

    // Constructor privado para EF Core
    private Loan() { }

    // Factory method para crear una nueva solicitud de préstamo
    public static Loan Create(Guid userId, decimal amount, int termMonths, string purpose)
    {
        ValidateAmount(amount);
        ValidateTermMonths(termMonths);
        ValidatePurpose(purpose);

        return new Loan
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Amount = amount,
            TermMonths = termMonths,
            Purpose = purpose.Trim(),
            Status = LoanStatus.Pending,
            RequestedAt = DateTime.UtcNow
        };
    }

    // Métodos de negocio
    public void Approve(Guid adminUserId)
    {
        ValidateCanBeProcessed();
        
        Status = LoanStatus.Approved;
        ProcessedAt = DateTime.UtcNow;
        ProcessedByUserId = adminUserId;
        RejectionReason = null;
    }

    public void Reject(Guid adminUserId, string reason)
    {
        ValidateCanBeProcessed();
        ValidateRejectionReason(reason);
        
        Status = LoanStatus.Rejected;
        ProcessedAt = DateTime.UtcNow;
        ProcessedByUserId = adminUserId;
        RejectionReason = reason.Trim();
    }

    public bool IsPending() => Status == LoanStatus.Pending;
    public bool IsApproved() => Status == LoanStatus.Approved;
    public bool IsRejected() => Status == LoanStatus.Rejected;

    public decimal CalculateMonthlyPayment()
    {
        // Fórmula simple de pago mensual (sin interés compuesto para simplificar)
        // En producción, usar fórmula de amortización real
        const decimal annualInterestRate = 0.12m; // 12% anual
        var monthlyInterestRate = annualInterestRate / 12;
        
        if (monthlyInterestRate == 0)
        {
            return Amount / TermMonths;
        }

        var numerator = Amount * monthlyInterestRate * (decimal)Math.Pow((double)(1 + monthlyInterestRate), TermMonths);
        var denominator = (decimal)Math.Pow((double)(1 + monthlyInterestRate), TermMonths) - 1;
        
        return Math.Round(numerator / denominator, 2);
    }

    public decimal CalculateTotalPayment()
    {
        return CalculateMonthlyPayment() * TermMonths;
    }

    // Validaciones privadas
    private void ValidateCanBeProcessed()
    {
        if (Status != LoanStatus.Pending)
        {
            throw new BusinessRuleException($"Loan cannot be processed. Current status: {Status}");
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        const decimal minAmount = 1000m;
        const decimal maxAmount = 1000000m;

        if (amount <= 0)
        {
            throw new ValidationException("Loan amount must be greater than zero.");
        }

        if (amount < minAmount)
        {
            throw new ValidationException($"Loan amount must be at least {minAmount:C}.");
        }

        if (amount > maxAmount)
        {
            throw new ValidationException($"Loan amount cannot exceed {maxAmount:C}.");
        }
    }

    private static void ValidateTermMonths(int termMonths)
    {
        const int minTerm = 6;
        const int maxTerm = 360; // 30 años

        if (termMonths < minTerm)
        {
            throw new ValidationException($"Loan term must be at least {minTerm} months.");
        }

        if (termMonths > maxTerm)
        {
            throw new ValidationException($"Loan term cannot exceed {maxTerm} months.");
        }
    }

    private static void ValidatePurpose(string purpose)
    {
        if (string.IsNullOrWhiteSpace(purpose))
        {
            throw new ValidationException("Loan purpose is required.");
        }

        if (purpose.Length < 10)
        {
            throw new ValidationException("Loan purpose must be at least 10 characters.");
        }

        if (purpose.Length > 500)
        {
            throw new ValidationException("Loan purpose cannot exceed 500 characters.");
        }
    }

    private static void ValidateRejectionReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ValidationException("Rejection reason is required.");
        }

        if (reason.Length < 10)
        {
            throw new ValidationException("Rejection reason must be at least 10 characters.");
        }

        if (reason.Length > 500)
        {
            throw new ValidationException("Rejection reason cannot exceed 500 characters.");
        }
    }
}
