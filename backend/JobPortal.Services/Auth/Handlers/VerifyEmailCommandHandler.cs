using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Common;
using JobPortal.Data.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Services.Auth.Handlers;

public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, OperationResult<bool>>
{
    private readonly ApplicationDbContext _dbContext;

    public VerifyEmailCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OperationResult<bool>> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var verification = await _dbContext.EmailVerifications
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == request.Token, cancellationToken);

        if (verification is null || verification.IsUsed || verification.ExpiresAtUtc < DateTime.UtcNow)
        {
            return OperationResult<bool>.Failure("Invalid or expired verification token.");
        }

        if (verification.User is null)
        {
            return OperationResult<bool>.Failure("User not found for verification token.");
        }

        verification.IsUsed = true;
        verification.VerifiedAtUtc = DateTime.UtcNow;
        verification.User.EmailConfirmed = true;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.Success(true, "Email successfully verified.");
    }
}
