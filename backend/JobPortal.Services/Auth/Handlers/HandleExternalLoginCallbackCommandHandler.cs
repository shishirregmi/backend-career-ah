using System.Security.Claims;
using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Auth.Contracts;
using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using JobPortal.Data.Context;
using JobPortal.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace JobPortal.Services.Auth.Handlers;

public class HandleExternalLoginCallbackCommandHandler : IRequestHandler<HandleExternalLoginCallbackCommand, OperationResult<ExternalLoginCallbackResponse>>
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public HandleExternalLoginCallbackCommandHandler(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        ITokenService tokenService,
        IConfiguration configuration)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _dbContext = dbContext;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    public async Task<OperationResult<ExternalLoginCallbackResponse>> Handle(HandleExternalLoginCallbackCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.RemoteError))
        {
            return OperationResult<ExternalLoginCallbackResponse>.Failure($"External provider error: {request.RemoteError}");
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info is null)
        {
            return OperationResult<ExternalLoginCallbackResponse>.Failure("Unable to load external login info.");
        }

        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            return OperationResult<ExternalLoginCallbackResponse>.Failure("No email claim returned from external provider.");
        }

        var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey)
                   ?? await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                var createErrors = createResult.Errors.Select(x => new AppError
                {
                    Code = x.Code,
                    Description = x.Description
                });
                return OperationResult<ExternalLoginCallbackResponse>.Failure("External user provisioning failed.", createErrors);
            }

            if (!await _dbContext.Roles.AnyAsync(x => x.Name == "User", cancellationToken))
            {
                await _dbContext.Roles.AddAsync(new IdentityRole("User"), cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            await _userManager.AddToRoleAsync(user, "User");
        }

        var addLoginResult = await _userManager.AddLoginAsync(user, info);
        if (!addLoginResult.Succeeded)
        {
            var alreadyLinked = addLoginResult.Errors.Any(x => x.Code == "LoginAlreadyAssociated");
            if (!alreadyLinked)
            {
                var errors = addLoginResult.Errors.Select(x => new AppError
                {
                    Code = x.Code,
                    Description = x.Description
                });
                return OperationResult<ExternalLoginCallbackResponse>.Failure("Failed to associate external login.", errors);
            }
        }

        var token = await _tokenService.CreateTokenAsync(user);
        var frontendBaseUrl = _configuration["Frontend:BaseUrl"] ?? "http://localhost:8081";
        var redirectTarget = $"{frontendBaseUrl}/oauth-callback?token={Uri.EscapeDataString(token.AccessToken)}";

        var response = new ExternalLoginCallbackResponse
        {
            RedirectUrl = redirectTarget
        };

        return OperationResult<ExternalLoginCallbackResponse>.Success(response, "External login successful.");
    }
}
