using LoanSystem.Application.DTOs;
using LoanSystem.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanSystem.API.Controllers;

/// <summary>
/// Controlador de préstamos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly RequestLoanUseCase _requestLoanUseCase;
    private readonly GetUserLoansUseCase _getUserLoansUseCase;
    private readonly GetAllLoansUseCase _getAllLoansUseCase;
    private readonly ApproveLoanUseCase _approveLoanUseCase;
    private readonly RejectLoanUseCase _rejectLoanUseCase;
    private readonly ILogger<LoansController> _logger;

    public LoansController(
        RequestLoanUseCase requestLoanUseCase,
        GetUserLoansUseCase getUserLoansUseCase,
        GetAllLoansUseCase getAllLoansUseCase,
        ApproveLoanUseCase approveLoanUseCase,
        RejectLoanUseCase rejectLoanUseCase,
        ILogger<LoansController> logger)
    {
        _requestLoanUseCase = requestLoanUseCase;
        _getUserLoansUseCase = getUserLoansUseCase;
        _getAllLoansUseCase = getAllLoansUseCase;
        _approveLoanUseCase = approveLoanUseCase;
        _rejectLoanUseCase = rejectLoanUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Solicitar un nuevo préstamo (solo usuarios regulares)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "User")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RequestLoan(
        [FromBody] RequestLoanRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        _logger.LogInformation("User {UserId} requesting loan for amount {Amount}", userId, request.Amount);

        var result = await _requestLoanUseCase.ExecuteAsync(userId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Loan request failed for user {UserId}: {Error}", userId, result.ErrorMessage);
            return BadRequest(new { error = result.ErrorMessage, errors = result.Errors });
        }

        _logger.LogInformation("Loan created successfully: {LoanId}", result.Data!.Id);
        return CreatedAtAction(nameof(GetMyLoans), new { }, result.Data);
    }

    /// <summary>
    /// Obtener mis préstamos
    /// </summary>
    [HttpGet("my-loans")]
    [ProducesResponseType(typeof(IEnumerable<LoanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyLoans(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        _logger.LogInformation("User {UserId} retrieving their loans", userId);

        var result = await _getUserLoansUseCase.ExecuteAsync(userId, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to retrieve loans for user {UserId}: {Error}", userId, result.ErrorMessage);
            return BadRequest(new { error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtener todos los préstamos (solo administradores)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<LoanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllLoans(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Admin retrieving all loans");

        var result = await _getAllLoansUseCase.ExecuteAsync(cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to retrieve all loans: {Error}", result.ErrorMessage);
            return BadRequest(new { error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Aprobar un préstamo (solo administradores)
    /// </summary>
    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveLoan(
        Guid id,
        CancellationToken cancellationToken)
    {
        var adminUserId = GetCurrentUserId();
        _logger.LogInformation("Admin {AdminId} approving loan {LoanId}", adminUserId, id);

        var result = await _approveLoanUseCase.ExecuteAsync(id, adminUserId, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to approve loan {LoanId}: {Error}", id, result.ErrorMessage);
            
            if (result.ErrorMessage?.Contains("not found") == true)
            {
                return NotFound(new { error = result.ErrorMessage });
            }
            
            return BadRequest(new { error = result.ErrorMessage });
        }

        _logger.LogInformation("Loan {LoanId} approved successfully", id);
        return Ok(result.Data);
    }

    /// <summary>
    /// Rechazar un préstamo (solo administradores)
    /// </summary>
    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectLoan(
        Guid id,
        [FromBody] RejectLoanRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = GetCurrentUserId();
        _logger.LogInformation("Admin {AdminId} rejecting loan {LoanId}", adminUserId, id);

        var result = await _rejectLoanUseCase.ExecuteAsync(id, request.Reason, adminUserId, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to reject loan {LoanId}: {Error}", id, result.ErrorMessage);
            
            if (result.ErrorMessage?.Contains("not found") == true)
            {
                return NotFound(new { error = result.ErrorMessage });
            }
            
            return BadRequest(new { error = result.ErrorMessage });
        }

        _logger.LogInformation("Loan {LoanId} rejected successfully", id);
        return Ok(result.Data);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }

        return Guid.Parse(userIdClaim);
    }
}
