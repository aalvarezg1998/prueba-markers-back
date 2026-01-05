using LoanSystem.Application.DTOs;
using LoanSystem.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace LoanSystem.API.Controllers;

/// <summary>
/// Controlador de autenticación
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserUseCase _registerUserUseCase;
    private readonly LoginUseCase _loginUseCase;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        RegisterUserUseCase registerUserUseCase,
        LoginUseCase loginUseCase,
        ILogger<AuthController> logger)
    {
        _registerUserUseCase = registerUserUseCase;
        _loginUseCase = loginUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    /// <param name="request">Datos de registro</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Token JWT y datos del usuario</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Registering new user: {Email}", request.Email);

        var result = await _registerUserUseCase.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Registration failed for {Email}: {Error}", request.Email, result.ErrorMessage);
            return BadRequest(new { error = result.ErrorMessage, errors = result.Errors });
        }

        _logger.LogInformation("User registered successfully: {Email}", request.Email);
        return Ok(result.Data);
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    /// <param name="request">Credenciales de login</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Token JWT y datos del usuario</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Login attempt for: {Email}", request.Email);

        var result = await _loginUseCase.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Login failed for {Email}: {Error}", request.Email, result.ErrorMessage);
            return Unauthorized(new { error = result.ErrorMessage });
        }

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);
        return Ok(result.Data);
    }
}
