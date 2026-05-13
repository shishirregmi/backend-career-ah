using JobPortal.Application.Auth.Commands;
using JobPortal.Application.Auth.DTOs;
using JobPortal.Application.Common;
using MediatR;

namespace JobPortal.Services.Auth.Handlers;

public class StartExternalLoginCommandHandler : IRequestHandler<StartExternalLoginCommand, OperationResult<ExternalLoginStartResponse>>
{
    public Task<OperationResult<ExternalLoginStartResponse>> Handle(StartExternalLoginCommand request, CancellationToken cancellationToken)
    {
        if (request.Provider is not "Google" and not "GitHub")
        {
            return Task.FromResult(OperationResult<ExternalLoginStartResponse>.Failure(
                "Unsupported provider. Use Google or GitHub.",
                [new AppError { Code = "UNSUPPORTED_PROVIDER", Description = "Provider must be Google or GitHub." }]));
        }

        var response = new ExternalLoginStartResponse
        {
            Provider = request.Provider,
            RedirectUrl = request.RedirectUrl
        };

        return Task.FromResult(OperationResult<ExternalLoginStartResponse>.Success(response, "External login initiated."));
    }
}
