using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Application.Auth.Commands;

public class RegisterUserCommand : IRequest<OperationResult<RegisterResponse>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FullName { get; set; }
}
