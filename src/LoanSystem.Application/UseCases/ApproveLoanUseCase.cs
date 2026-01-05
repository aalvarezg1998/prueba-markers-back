using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Application.UseCases;

/// <summary>
/// Caso de uso: Aprobar un préstamo (solo Admin)
/// </summary>
public class ApproveLoanUseCase
{
    private readonly ILoanRepository _loanRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveLoanUseCase(
        ILoanRepository loanRepository,
        ICacheService cacheService,
        IUnitOfWork unitOfWork)
    {
        _loanRepository = loanRepository;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoanDto>> ExecuteAsync(
        Guid loanId,
        Guid adminUserId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Obtener préstamo con información del usuario
            var loan = await _loanRepository.GetByIdWithUserAsync(loanId, cancellationToken);
            
            if (loan == null)
            {
                return Result<LoanDto>.Failure("Loan not found.");
            }

            // Aprobar usando el método del dominio
            loan.Approve(adminUserId);

            // Persistir
            await _loanRepository.UpdateAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Invalidar cachés relevantes
            await _cacheService.RemoveAsync($"user-loans-{loan.UserId}", cancellationToken);
            await _cacheService.RemoveAsync("all-loans", cancellationToken);
            await _cacheService.RemoveAsync("pending-loans", cancellationToken);

            // Mapear a DTO
            var loanDto = new LoanDto(
                loan.Id,
                loan.UserId,
                loan.User.FullName,
                loan.User.Email,
                loan.Amount,
                loan.TermMonths,
                loan.Purpose,
                loan.Status.ToString(),
                loan.CalculateMonthlyPayment(),
                loan.CalculateTotalPayment(),
                loan.RequestedAt,
                loan.ProcessedAt,
                loan.ProcessedByUser?.FullName,
                loan.RejectionReason
            );

            return Result<LoanDto>.Success(loanDto);
        }
        catch (BusinessRuleException ex)
        {
            return Result<LoanDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<LoanDto>.Failure($"An error occurred: {ex.Message}");
        }
    }
}
