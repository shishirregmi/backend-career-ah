using JobPortal.Application.Auth.DTOs;
using JobPortal.Data.Entities;

namespace JobPortal.Application.Auth.Contracts;

public interface ITokenService
{
    Task<AuthResponse> CreateTokenAsync(ApplicationUser user);
}
