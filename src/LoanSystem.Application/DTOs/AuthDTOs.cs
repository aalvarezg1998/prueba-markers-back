using LoanSystem.Domain.Enums;

namespace LoanSystem.Application.DTOs;

/// <summary>
/// DTO para registro de usuario
/// </summary>
public record RegisterUserRequest(
    string Email,
    string Password,
    string FullName,
    UserRole Role = UserRole.User
);

/// <summary>
/// DTO para login
/// </summary>
public record LoginRequest(
    string Email,
    string Password
);

/// <summary>
/// DTO para respuesta de autenticación
/// </summary>
public record AuthResponse(
    string Token,
    Guid UserId,
    string Email,
    string FullName,
    string Role
);

/// <summary>
/// DTO para información de usuario
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    DateTime CreatedAt
);
