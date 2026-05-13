using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using JobPortal.Data.Context;
using JobPortal.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Services.Auth.Handlers;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<RegisterResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;

    public RegisterUserCommandHandler(UserManager<ApplicationUser> userManager, ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<OperationResult<RegisterResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return OperationResult<RegisterResponse>.Failure("Email already registered.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            EmailConfirmed = false
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(x => new AppError
            {
                Code = x.Code,
                Description = x.Description
            });
            return OperationResult<RegisterResponse>.Failure("User registration failed.", errors);
        }

        if (!await _dbContext.Roles.AnyAsync(x => x.Name == "User", cancellationToken))
        {
            await _dbContext.Roles.AddAsync(new IdentityRole("User"), cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        await _userManager.AddToRoleAsync(user, "User");

        var verificationToken = Convert.ToHexString(Guid.NewGuid().ToByteArray());
        var emailVerification = new EmailVerification
        {
            UserId = user.Id,
            Token = verificationToken,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(24)
        };

        await _dbContext.EmailVerifications.AddAsync(emailVerification, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new RegisterResponse
        {
            Message = "Registration successful. Retrieve verification token from EmailVerifications table and call /api/v1/auth/verify-email.",
            UserId = user.Id
        };

        return OperationResult<RegisterResponse>.Success(response, "User registered successfully.");
    }
}
