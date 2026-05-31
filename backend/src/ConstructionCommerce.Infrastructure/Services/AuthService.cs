using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ConstructionCommerce.Application.Abstractions;
using ConstructionCommerce.Application.DTOs;
using ConstructionCommerce.Domain.Entities;
using ConstructionCommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
namespace ConstructionCommerce.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly CommerceDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<ApplicationUser> _hasher = new();
    public AuthService(CommerceDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _db.Users.AnyAsync(x => x.Email == request.Email, ct)) throw new InvalidOperationException("Email already registered.");
        var role = await _db.Roles.SingleAsync(x => x.Name == "Customer", ct);
        var user = new ApplicationUser { FullName = request.FullName, Email = request.Email, PhoneNumber = request.PhoneNumber };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        user.Roles.Add(new UserRoleMap { User = user, Role = role });
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return await IssueAsync(user, ct);
    }
    public async Task<AuthResponse> LoginAsync(AuthRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.Include(x => x.Roles).ThenInclude(x => x.Role).SingleOrDefaultAsync(x => x.Email == request.Email && x.IsActive, ct)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed) throw new UnauthorizedAccessException("Invalid credentials.");
        return await IssueAsync(user, ct);
    }
    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var token = await _db.RefreshTokens.Include(x => x.User).ThenInclude(x => x.Roles).ThenInclude(x => x.Role).SingleOrDefaultAsync(x => x.Token == refreshToken && !x.Revoked, ct)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");
        if (token.ExpiresAt <= DateTime.UtcNow) throw new UnauthorizedAccessException("Refresh token expired.");
        token.Revoked = true;
        return await IssueAsync(token.User, ct);
    }
    private async Task<AuthResponse> IssueAsync(ApplicationUser user, CancellationToken ct)
    {
        if (!user.Roles.Any()) await _db.Entry(user).Collection(x => x.Roles).Query().Include(x => x.Role).LoadAsync(ct);
        var roles = user.Roles.Select(x => x.Role.Name).ToArray();
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:AccessTokenMinutes"] ?? "60"));
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new(JwtRegisteredClaimNames.Email, user.Email), new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Name, user.FullName) };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var token = new JwtSecurityToken(_configuration["Jwt:Issuer"], _configuration["Jwt:Audience"], claims, expires: expires, signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _db.RefreshTokens.Add(new RefreshToken { UserId = user.Id, Token = refresh, ExpiresAt = DateTime.UtcNow.AddDays(14) });
        await _db.SaveChangesAsync(ct);
        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), refresh, expires, new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber, roles));
    }
}
