namespace WorkflowAutomation.Infrastructure.Security;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Account lockout service preventing brute force attacks.
/// Tracks failed login attempts and locks accounts after threshold.
/// </summary>
public interface IAccountLockoutService
{
    /// <summary>
    /// Check if account is currently locked
    /// </summary>
    Task<bool> IsAccountLockedAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Record a failed login attempt
    /// </summary>
    Task RecordFailedAttemptAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reset failed attempts after successful login
    /// </summary>
    Task ResetFailedAttemptsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get current failed attempt count
    /// </summary>
    Task<int> GetFailedAttemptCountAsync(Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Account lockout implementation using in-database tracking
/// </summary>
public class AccountLockoutService : IAccountLockoutService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<AccountLockoutService> _logger;

    // Lockout configuration
    private const int MaxFailedAttempts = 5;
    private const int LockoutDurationMinutes = 15;

    public AccountLockoutService(AppDbContext dbContext, ILogger<AccountLockoutService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<bool> IsAccountLockedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
            return false;

        // Account is locked if:
        // 1. FailedLoginAttempts >= MaxFailedAttempts
        // 2. LockoutEndTime is in the future
        if (user.FailedLoginAttempts >= MaxFailedAttempts && 
            user.LockoutEndTime.HasValue && 
            user.LockoutEndTime > DateTime.UtcNow)
        {
            return true;
        }

        // If lockout period has expired, unlock automatically
        if (user.LockoutEndTime.HasValue && user.LockoutEndTime <= DateTime.UtcNow)
        {
            user.UnlockAccount();
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Account unlocked after lockout period: UserId={UserId}", userId);
        }

        return false;
    }

    public async Task RecordFailedAttemptAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Failed to find user for lockout: UserId={UserId}", userId);
            return;
        }

        user.IncrementFailedLoginAttempts();

        // Lock account after MaxFailedAttempts attempts
        if (user.FailedLoginAttempts >= MaxFailedAttempts)
        {
            user.LockAccount(DateTime.UtcNow.AddMinutes(LockoutDurationMinutes));
            _logger.LogWarning("Account locked due to failed attempts: UserId={UserId}, Attempts={Attempts}",
                userId, user.FailedLoginAttempts);
        }
        else
        {
            _logger.LogWarning("Failed login attempt recorded: UserId={UserId}, Attempts={Attempts}",
                userId, user.FailedLoginAttempts);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetFailedAttemptsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
            return;

        user.ResetFailedLoginAttempts();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Failed attempts reset: UserId={UserId}", userId);
    }

    public async Task<int> GetFailedAttemptCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        return user?.FailedLoginAttempts ?? 0;
    }
}
