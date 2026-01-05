using LoanSystem.Domain.Enums;

namespace LoanSystem.Application.DTOs;

/// <summary>
/// DTO para solicitar un préstamo
/// </summary>
public record RequestLoanRequest(
    decimal Amount,
    int TermMonths,
    string Purpose
);

/// <summary>
/// DTO para aprobar un préstamo
/// </summary>
public record ApproveLoanRequest(
    Guid LoanId
);

/// <summary>
/// DTO para rechazar un préstamo
/// </summary>
public record RejectLoanRequest(
    Guid LoanId,
    string Reason
);

/// <summary>
/// DTO para respuesta de préstamo
/// </summary>
public record LoanDto(
    Guid Id,
    Guid UserId,
    string UserName,
    string UserEmail,
    decimal Amount,
    int TermMonths,
    string Purpose,
    string Status,
    decimal MonthlyPayment,
    decimal TotalPayment,
    DateTime RequestedAt,
    DateTime? ProcessedAt,
    string? ProcessedByUserName,
    string? RejectionReason
);

/// <summary>
/// DTO para respuesta simplificada de préstamo
/// </summary>
public record LoanSummaryDto(
    Guid Id,
    decimal Amount,
    int TermMonths,
    string Status,
    DateTime RequestedAt
);
