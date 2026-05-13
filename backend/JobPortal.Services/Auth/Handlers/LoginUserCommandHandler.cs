using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Auth.Contracts;
using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using JobPortal.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Services.Auth.Handlers;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, OperationResult<AuthResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public LoginUserCommandHandler(UserManager<ApplicationUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<OperationResult<AuthResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return OperationResult<AuthResponse>.Failure("Invalid credentials.");
        }

        if (!user.EmailConfirmed)
        {
            return OperationResult<AuthResponse>.Failure("Email is not verified.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            return OperationResult<AuthResponse>.Failure("Invalid credentials.");
        }

        var token = await _tokenService.CreateTokenAsync(user);
        return OperationResult<AuthResponse>.Success(token, "Login successful.");
    }
}
