using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Application.Auth.Commands;

public class ChangePasswordCommand : IRequest<OperationResult<bool>>
{
    public string? UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
