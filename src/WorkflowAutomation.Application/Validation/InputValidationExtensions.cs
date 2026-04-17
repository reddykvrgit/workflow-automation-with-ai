namespace WorkflowAutomation.Application.Validation;

using FluentValidation;

/// <summary>
/// Input validation extension methods for common fields
/// </summary>
public static class InputValidationExtensions
{
    /// <summary>
    /// Validate email address
    /// </summary>
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(254).WithMessage("Email must not exceed 254 characters")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$").WithMessage("Email format is invalid");
    }

    /// <summary>
    /// Validate strong password (must include uppercase, lowercase, digit, special char)
    /// </summary>
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(12).WithMessage("Password must be at least 12 characters")
            .MaximumLength(128).WithMessage("Password must not exceed 128 characters")
            .Matches("[A-Z]").WithMessage("Password must contain uppercase letters")
            .Matches("[a-z]").WithMessage("Password must contain lowercase letters")
            .Matches("[0-9]").WithMessage("Password must contain numbers")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain special characters")
            .Must(pwd => !pwd.Contains(" ")).WithMessage("Password must not contain spaces");
    }

    /// <summary>
    /// Validate tenant slug (alphanumeric, hyphens, underscores only)
    /// </summary>
    public static IRuleBuilderOptions<T, string> TenantSlug<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Tenant slug is required")
            .Length(1, 64).WithMessage("Tenant slug must be between 1 and 64 characters")
            .Matches("^[a-z0-9][a-z0-9-_]*[a-z0-9]$").WithMessage("Tenant slug must start and end with alphanumeric, contain only lowercase letters, numbers, hyphens, and underscores");
    }

    /// <summary>
    /// Validate URL (properly formatted http/https)
    /// </summary>
    public static IRuleBuilderOptions<T, string> ValidUrl<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && 
                        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("URL must be a valid HTTP or HTTPS URL");
    }

    /// <summary>
    /// Validate string contains no SQL injection attempts
    /// </summary>
    public static IRuleBuilderOptions<T, string> NoSqlInjection<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        var sqlKeywords = new[] { "DROP", "DELETE", "TRUNCATE", "INSERT", "UPDATE", "SELECT", "EXEC", "EXECUTE", "--", ";", "/*", "*/" };

        return ruleBuilder
            .Must(value => !sqlKeywords.Any(keyword => value?.ToUpper().Contains(keyword) ?? false))
            .WithMessage("Input contains potentially dangerous characters");
    }

    /// <summary>
    /// Validate string contains no XSS attempts
    /// </summary>
    public static IRuleBuilderOptions<T, string> NoXss<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        var xssPatterns = new[] { "<script", "javascript:", "onerror=", "onclick=", "<iframe", "<embed", "<object" };

        return ruleBuilder
            .Must(value => !xssPatterns.Any(pattern => value?.ToLower().Contains(pattern) ?? false))
            .WithMessage("Input contains potentially dangerous characters");
    }

    /// <summary>
    /// Validate GUID format
    /// </summary>
    public static IRuleBuilderOptions<T, string> ValidGuid<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("GUID is required")
            .Must(x => Guid.TryParse(x, out _)).WithMessage("Invalid GUID format");
    }

    /// <summary>
    /// Validate no request size larger than specification
    /// </summary>
    public static IRuleBuilderOptions<T, string> MaxLength<T>(
        this IRuleBuilder<T, string> ruleBuilder, int maxLength)
    {
        return ruleBuilder
            .Length(0, maxLength).WithMessage($"Must not exceed {maxLength} characters");
    }
}
