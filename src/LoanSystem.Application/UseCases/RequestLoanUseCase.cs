using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Application.UseCases;

/// <summary>
/// Caso de uso: Solicitar un préstamo
/// </summary>
public class RequestLoanUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public RequestLoanUseCase(
        IUserRepository userRepository,
        ILoanRepository loanRepository,
        ICacheService cacheService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _loanRepository = loanRepository;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoanDto>> ExecuteAsync(
        Guid userId,
        RequestLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Obtener usuario
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user == null)
            {
                return Result<LoanDto>.Failure("User not found.");
            }

            // Validar que el usuario puede solicitar préstamos
            if (!user.CanRequestLoan())
            {
                return Result<LoanDto>.Failure(
                    "You cannot request a loan. You may have reached the maximum number of pending loans (3) or you are not a regular user."
                );
            }

            // Crear préstamo usando el factory method del dominio
            var loan = Loan.Create(
                userId,
                request.Amount,
                request.TermMonths,
                request.Purpose
            );

            // Persistir
            await _loanRepository.AddAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Invalidar caché de préstamos del usuario
            await _cacheService.RemoveAsync($"user-loans-{userId}", cancellationToken);
            await _cacheService.RemoveAsync("all-loans", cancellationToken);

            // Mapear a DTO
            var loanDto = new LoanDto(
                loan.Id,
                loan.UserId,
                user.FullName,
                user.Email,
                loan.Amount,
                loan.TermMonths,
                loan.Purpose,
                loan.Status.ToString(),
                loan.CalculateMonthlyPayment(),
                loan.CalculateTotalPayment(),
                loan.RequestedAt,
                loan.ProcessedAt,
                null,
                loan.RejectionReason
            );

            return Result<LoanDto>.Success(loanDto);
        }
        catch (ValidationException ex)
        {
            return Result<LoanDto>.Failure(ex.Message);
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
