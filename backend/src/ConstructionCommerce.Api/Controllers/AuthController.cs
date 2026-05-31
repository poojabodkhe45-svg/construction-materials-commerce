using ConstructionCommerce.Application.Abstractions;
using ConstructionCommerce.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
namespace ConstructionCommerce.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;
    [HttpPost("register")] public Task<AuthResponse> Register(RegisterRequest request, CancellationToken ct) => _auth.RegisterAsync(request, ct);
    [HttpPost("login")] public Task<AuthResponse> Login(AuthRequest request, CancellationToken ct) => _auth.LoginAsync(request, ct);
    [HttpPost("refresh")] public Task<AuthResponse> Refresh([FromBody] string refreshToken, CancellationToken ct) => _auth.RefreshAsync(refreshToken, ct);
}
