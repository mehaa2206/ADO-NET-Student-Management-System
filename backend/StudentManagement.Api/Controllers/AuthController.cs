using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Api.Data;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Models;

namespace StudentManagement.Api.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class AuthController(IUserRepository users, IConfiguration config) : ControllerBase
{
    [HttpPost("register"), AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(email, ct) is not null) return Conflict(new { message = "Email already registered." });
        var user = new AppUser { Name=request.Name.Trim(), DateOfBirth=request.DateOfBirth!.Value,
            Designation=request.Designation, Email=email, PasswordHash=BCrypt.Net.BCrypt.HashPassword(request.Password) };
        var id = await users.CreateAsync(user, ct);
        return Ok(new { id, message = "Account registered. Please log in." });
    }

    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Designation)
        };
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddHours(2), signingCredentials: credentials);
        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token),
            user = new { user.Id, user.Name, user.Email, role = user.Designation } });
    }

    [HttpGet("me"), Authorize]
    public IActionResult Me() => Ok(new { id=User.FindFirstValue(ClaimTypes.NameIdentifier),
        name=User.Identity?.Name, email=User.FindFirstValue(ClaimTypes.Email), role=User.FindFirstValue(ClaimTypes.Role) });
}
