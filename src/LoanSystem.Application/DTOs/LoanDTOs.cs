using LoanSystem.Domain.Enums;

namespace LoanSystem.Application.DTOs;

public record RequestLoanRequest(
    decimal Amount,
    int TermMonths,
    string Purpose
);

public record ApproveLoanRequest(
    Guid LoanId
);

public record RejectLoanRequest(
    Guid LoanId,
    string Reason
);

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

public record LoanSummaryDto(
    Guid Id,
    decimal Amount,
    int TermMonths,
    string Status,
    DateTime RequestedAt
);
