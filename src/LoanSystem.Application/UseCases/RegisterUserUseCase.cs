using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;
using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Exceptions;

namespace LoanSystem.Application.UseCases;

public class RegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserUseCase(
        IUserRepository userRepository,
        IAuthService authService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _authService = authService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResponse>> ExecuteAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            {
                return Result<AuthResponse>.Failure("Email is already in use.");
            }

            var passwordHash = _authService.HashPassword(request.Password);

            var user = User.Create(
                request.Email,
                passwordHash,
                request.FullName,
                request.Role
            );

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var token = _authService.GenerateToken(
                user.Id,
                user.Email,
                user.Role.ToString()
            );

            var response = new AuthResponse(
                token,
                user.Id,
                user.Email,
                user.FullName,
                user.Role.ToString()
            );

            return Result<AuthResponse>.Success(response);
        }
        catch (ValidationException ex)
        {
            return Result<AuthResponse>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<AuthResponse>.Failure($"An error occurred: {ex.Message}");
        }
    }
}
