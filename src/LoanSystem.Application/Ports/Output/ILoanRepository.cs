using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;

namespace LoanSystem.Application.Ports.Output;

/// <summary>
/// Puerto de salida: Repositorio de préstamos
/// </summary>
public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Loan?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Loan>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Loan>> GetAllWithUsersAsync(CancellationToken cancellationToken = default);
    Task<Loan> AddAsync(Loan loan, CancellationToken cancellationToken = default);
    Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<int> CountPendingByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
