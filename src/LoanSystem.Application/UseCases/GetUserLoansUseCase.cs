using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Application.UseCases;

/// <summary>
/// Caso de uso: Obtener préstamos de un usuario
/// </summary>
public class GetUserLoansUseCase
{
    private readonly ILoanRepository _loanRepository;
    private readonly ICacheService _cacheService;

    public GetUserLoansUseCase(
        ILoanRepository loanRepository,
        ICacheService cacheService)
    {
        _loanRepository = loanRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<IEnumerable<LoanDto>>> ExecuteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Intentar obtener del caché
            var cacheKey = $"user-loans-{userId}";
            var cachedLoans = await _cacheService.GetAsync<List<LoanDto>>(cacheKey, cancellationToken);
            
            if (cachedLoans != null)
            {
                return Result<IEnumerable<LoanDto>>.Success(cachedLoans);
            }

            // Obtener de la base de datos
            var loans = await _loanRepository.GetByUserIdAsync(userId, cancellationToken);
            
            var loanDtos = loans.Select(loan => new LoanDto(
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
            )).ToList();

            // Guardar en caché por 10 minutos
            await _cacheService.SetAsync(
                cacheKey,
                loanDtos,
                TimeSpan.FromMinutes(10),
                cancellationToken
            );

            return Result<IEnumerable<LoanDto>>.Success(loanDtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<LoanDto>>.Failure($"An error occurred: {ex.Message}");
        }
    }
}
