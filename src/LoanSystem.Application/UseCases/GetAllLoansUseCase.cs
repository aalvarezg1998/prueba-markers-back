using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;

namespace LoanSystem.Application.UseCases;

public class GetAllLoansUseCase
{
    private readonly ILoanRepository _loanRepository;
    private readonly ICacheService _cacheService;

    public GetAllLoansUseCase(
        ILoanRepository loanRepository,
        ICacheService cacheService)
    {
        _loanRepository = loanRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<IEnumerable<LoanDto>>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = "all-loans";
            var cachedLoans = await _cacheService.GetAsync<List<LoanDto>>(cacheKey, cancellationToken);

            if (cachedLoans != null)
            {
                return Result<IEnumerable<LoanDto>>.Success(cachedLoans);
            }

            var loans = await _loanRepository.GetAllWithUsersAsync(cancellationToken);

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
            )).OrderByDescending(l => l.RequestedAt).ToList();

            await _cacheService.SetAsync(
                cacheKey,
                loanDtos,
                TimeSpan.FromMinutes(5),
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
