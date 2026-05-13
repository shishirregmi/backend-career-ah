using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Application.Auth.Commands;

public class VerifyEmailCommand : IRequest<OperationResult<bool>>
{
    public string Token { get; set; } = string.Empty;
}
