namespace JobPortal.Application.Auth.DTOs;

public class ExternalLoginStartResponse
{
    public string Provider { get; set; } = string.Empty;
    public string RedirectUrl { get; set; } = string.Empty;
}
