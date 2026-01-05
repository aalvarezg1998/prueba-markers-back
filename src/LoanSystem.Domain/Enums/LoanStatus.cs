namespace LoanSystem.Domain.Enums;

/// <summary>
/// Estados posibles de un préstamo
/// </summary>
public enum LoanStatus
{
    /// <summary>
    /// Préstamo pendiente de aprobación
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Préstamo aprobado
    /// </summary>
    Approved = 1,
    
    /// <summary>
    /// Préstamo rechazado
    /// </summary>
    Rejected = 2
}
