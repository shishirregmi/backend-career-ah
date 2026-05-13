using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Application.Auth.Commands;

public class StartExternalLoginCommand : IRequest<OperationResult<ExternalLoginStartResponse>>
{
    public string Provider { get; set; } = string.Empty;
    public string RedirectUrl { get; set; } = string.Empty;
}
