using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Common;
using JobPortal.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Services.Auth.Handlers;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, OperationResult<bool>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ChangePasswordCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<OperationResult<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
        {
            return OperationResult<bool>.Failure("Invalid JWT claims.",
                [new AppError { Code = "INVALID_USER_CONTEXT", Description = "Authenticated user identifier is missing." }]);
        }

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            return OperationResult<bool>.Failure("User not found.");
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(x => new AppError
            {
                Code = x.Code,
                Description = x.Description
            });
            return OperationResult<bool>.Failure("Password change failed.", errors);
        }

        return OperationResult<bool>.Success(true, "Password changed successfully.");
    }
}
