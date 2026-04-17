namespace WorkflowAutomation.Application.Features.Auth.Validators;

using FluentValidation;
using WorkflowAutomation.Application.Features.Auth.Commands;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");

        RuleFor(x => x.TenantSlug)
            .NotEmpty().WithMessage("Tenant slug is required")
            .Length(1, 32).WithMessage("Tenant slug must be between 1 and 32 characters");
    }
}
