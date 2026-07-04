using CleanArchitectureTemplate.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CleanArchitectureTemplate.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User?
        .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    public string? UserName => _httpContextAccessor.HttpContext?.User?
        .FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
}
