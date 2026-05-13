using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Application.Auth.Commands;

public class HandleExternalLoginCallbackCommand : IRequest<OperationResult<ExternalLoginCallbackResponse>>
{
    public string? ReturnUrl { get; set; }
    public string? RemoteError { get; set; }
}
