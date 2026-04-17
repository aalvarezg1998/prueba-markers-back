using LoanSystem.Domain.Enums;

namespace LoanSystem.Application.DTOs;

public record RegisterUserRequest(
    string Email,
    string Password,
    string FullName,
    UserRole Role = UserRole.User
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    Guid UserId,
    string Email,
    string FullName,
    string Role
);

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    DateTime CreatedAt
);
