namespace LoanSystem.Domain.Enums;

/// <summary>
/// Roles de usuario en el sistema
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Usuario regular que puede solicitar préstamos
    /// </summary>
    User = 0,
    
    /// <summary>
    /// Administrador que puede aprobar/rechazar préstamos
    /// </summary>
    Admin = 1
}
