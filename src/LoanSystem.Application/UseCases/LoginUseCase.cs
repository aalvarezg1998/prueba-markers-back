using LoanSystem.Application.DTOs;
using LoanSystem.Application.Ports.Output;

namespace LoanSystem.Application.UseCases;

/// <summary>
/// Caso de uso: Iniciar sesión
/// </summary>
public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;

    public LoginUseCase(
        IUserRepository userRepository,
        IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    public async Task<Result<AuthResponse>> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Buscar usuario por email
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            
            if (user == null)
            {
                return Result<AuthResponse>.Failure("Invalid email or password.");
            }

            // Verificar contraseña
            if (!_authService.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Result<AuthResponse>.Failure("Invalid email or password.");
            }

            // Generar token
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
        catch (Exception ex)
        {
            return Result<AuthResponse>.Failure($"An error occurred: {ex.Message}");
        }
    }
}
