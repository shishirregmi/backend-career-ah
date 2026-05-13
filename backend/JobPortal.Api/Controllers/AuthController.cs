using System.Security.Claims;
using Asp.Versioning;
using JobPortal.Api.Contracts;
using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Auth.DTOs;
using JobPortal.Data.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Api.Controllers;

[ApiVersion("1.0")]
public class AuthController : ApiControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthController(
        SignInManager<ApplicationUser> signInManager,
        IMediator mediator,
        IConfiguration configuration)
    {
        _signInManager = signInManager;
        _mediator = mediator;
        _configuration = configuration;
    }

    /// <summary>
    /// Registers a user with email/password and stores an email verification token in the database.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<RegisterResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _mediator.Send(new RegisterUserCommand
        {
            Email = request.Email,
            Password = request.Password,
            FullName = request.FullName,
        });

        if (!result.IsSuccess)
        {
            var errors = result.Errors?.Select(x => new ApiError { Code = x.Code, Description = x.Description });
            return ApiBadRequest(result.Message, errors);
        }

        return ApiCreated(result.Data!, result.Message);
    }

    /// <summary>
    /// Verifies a user's email using a token persisted in the EmailVerifications table.
    /// </summary>
    [HttpPost("verify-email")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var result = await _mediator.Send(new VerifyEmailCommand { Token = request.Token });
        if (!result.IsSuccess)
        {
            var errors = result.Errors?.Select(x => new ApiError { Code = x.Code, Description = x.Description });
            return ApiBadRequest(result.Message, errors);
        }

        return ApiOk(new { verified = result.Data }, result.Message);
    }

    /// <summary>
    /// Logs in a user with email/password and returns a JWT token.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _mediator.Send(new LoginUserCommand
        {
            Email = request.Email,
            Password = request.Password
        });

        if (!result.IsSuccess)
        {
            return ApiUnauthorized(result.Message);
        }

        return ApiOk(result.Data!, result.Message);
    }

    /// <summary>
    /// Changes current authenticated user's password.
    /// </summary>
    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);

        var result = await _mediator.Send(new ChangePasswordCommand
        {
            UserId = userId,
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword
        });

        if (!result.IsSuccess)
        {
            var errors = result.Errors?.Select(x => new ApiError
            {
                Code = x.Code,
                Description = x.Description
            });

            if (result.Message == "User not found." || result.Message == "Invalid JWT claims.")
            {
                return ApiUnauthorized(result.Message);
            }

            return ApiBadRequest(result.Message, errors);
        }

        return ApiOk(new { changed = result.Data }, result.Message);
    }

    /// <summary>
    /// Starts OAuth login flow for Google or GitHub.
    /// </summary>
    [HttpGet("external-login/{provider}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    public async Task<IActionResult> ExternalLogin([FromRoute] string provider, [FromQuery] string? returnUrl)
    {
        var providerConfigured = provider switch
        {
            "Google" => !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientId"]) &&
                         !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientSecret"]),
            "GitHub" => !string.IsNullOrWhiteSpace(_configuration["Authentication:GitHub:ClientId"]) &&
                        !string.IsNullOrWhiteSpace(_configuration["Authentication:GitHub:ClientSecret"]),
            _ => false
        };

        if (!providerConfigured)
        {
            return ApiBadRequest($"{provider} authentication is not configured.");
        }

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Auth", new { returnUrl }) ?? string.Empty;
        var result = await _mediator.Send(new StartExternalLoginCommand
        {
            Provider = provider,
            RedirectUrl = redirectUrl
        });

        if (!result.IsSuccess)
        {
            var errors = result.Errors?.Select(x => new ApiError { Code = x.Code, Description = x.Description });
            return ApiBadRequest(result.Message, errors);
        }

        var properties = _signInManager.ConfigureExternalAuthenticationProperties(result.Data!.Provider, result.Data.RedirectUrl);
        return Challenge(properties, result.Data.Provider);
    }

    /// <summary>
    /// OAuth callback endpoint. Creates/links local user and issues JWT.
    /// </summary>
    [HttpGet("external-login-callback")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExternalLoginCallback([FromQuery] string? returnUrl = null, [FromQuery] string? remoteError = null)
    {
        var result = await _mediator.Send(new HandleExternalLoginCallbackCommand
        {
            ReturnUrl = returnUrl,
            RemoteError = remoteError
        });

        if (!result.IsSuccess)
        {
            var errors = result.Errors?.Select(x => new ApiError { Code = x.Code, Description = x.Description });
            return ApiBadRequest(result.Message, errors);
        }

        return LocalRedirect(result.Data!.RedirectUrl);
    }

    /// <summary>
    /// Sample admin-only endpoint to validate RBAC wiring.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult AdminOnly()
    {
        return ApiOk(new { isAdmin = true }, "Admin access granted.");
    }
}
