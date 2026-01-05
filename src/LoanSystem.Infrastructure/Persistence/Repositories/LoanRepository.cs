using LoanSystem.Application.Ports.Output;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanSystem.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementación del repositorio de préstamos
/// </summary>
public class LoanRepository : ILoanRepository
{
    private readonly LoanDbContext _context;

    public LoanRepository(LoanDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<Loan?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.ProcessedByUser)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.ProcessedByUser)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.ProcessedByUser)
            .Where(l => l.Status == status)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetAllWithUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.ProcessedByUser)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Loan> AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        await _context.Loans.AddAsync(loan, cancellationToken);
        return loan;
    }

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        _context.Loans.Update(loan);
        return Task.CompletedTask;
    }

    public async Task<int> CountPendingByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .CountAsync(l => l.UserId == userId && l.Status == LoanStatus.Pending, cancellationToken);
    }
}
