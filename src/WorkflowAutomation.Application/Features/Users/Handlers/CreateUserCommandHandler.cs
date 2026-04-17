namespace WorkflowAutomation.Application.Features.Users.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Users.Commands;
using WorkflowAutomation.Domain.Aggregates.Roles;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles user creation: hashes password, creates User entity, assigns role, persists.
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResponse>
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITenantContext _tenantContext;

    public CreateUserCommandHandler(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        ITenantContext tenantContext)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tenantContext = tenantContext;
    }

    public async Task<CreateUserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Check for duplicate email within tenant
        var emailExists = await _context.Users
            .AnyAsync(u => u.TenantId == tenantId && u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (emailExists)
            throw new InvalidOperationException($"A user with email '{request.Email}' already exists in this tenant");

        // Hash password
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        // Create user entity
        var user = User.Create(tenantId, request.Email, passwordHash, request.FirstName, request.LastName);
        _context.Users.Add(user);

        // Find the matching role for the tenant
        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.RoleType == request.RoleType && r.IsActive, cancellationToken)
            ?? throw new InvalidOperationException($"Role '{request.RoleType}' not found for this tenant");

        // Create user-role assignment
        var userRole = UserRole.Create(user.Id, role.Id);
        _context.UserRoles.Add(userRole);

        role.AddUser();

        await _context.SaveChangesAsync(cancellationToken);

        return new CreateUserResponse
        {
            UserId = user.Id,
            Email = user.Email
        };
    }
}
