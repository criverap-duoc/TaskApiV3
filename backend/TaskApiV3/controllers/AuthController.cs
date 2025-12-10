// backend\TaskApiV3\controllers\AuthController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskApiV3.Data;
using TaskApiV3.Models;

namespace TaskApiV3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly SecurityKey _signingKey;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, IConfiguration config, SecurityKey signingKey, ILogger<AuthController> logger)
    {
        _db = db;
        _config = config;
        _signingKey = signingKey;
        _logger = logger;
    }

    // =====================================================================
    // REGISTER
    // =====================================================================
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try
        {
            if (dto is null)
                return BadRequest(new { error = "Invalid payload" });

            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { error = "All fields are required." });
            }

            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { error = "Email already registered." });

            if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
                return BadRequest(new { error = "Username already taken." });

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role ?? "user"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            _logger.LogInformation("New user registered: {UserId} ({Username})", user.Id, user.Username);

            return Ok(new
            {
                message = "User registered successfully",
                user = new { user.Id, user.Username, user.Email, user.Role }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Register");
            return StatusCode(500, new { error = "Server error", detail = ex.Message });
        }
    }

    // =====================================================================
    // LOGIN
    // =====================================================================
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { error = "Email/username and password are required." });

            // Support both email and username sent from client
            User? user = null;
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            }
            if (user == null && !string.IsNullOrWhiteSpace(dto.Username))
            {
                user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            }

            if (user == null)
            {
                _logger.LogWarning("Login failed: user not found for identifier (email:{Email}, username:{Username})", dto.Email, dto.Username);
                return Unauthorized(new { error = "Invalid credentials." });
            }

            bool pwOk;
            try
            {
                pwOk = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password verify failed for user {UserId}", user.Id);
                return StatusCode(500, new { error = "Server error verifying password." });
            }

            if (!pwOk)
            {
                _logger.LogWarning("Login failed: incorrect password for user {UserId}", user.Id);
                return Unauthorized(new { error = "Invalid credentials." });
            }

            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken(user);

            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            _logger.LogInformation("User {UserId} logged in", user.Id);

            return Ok(new
            {
                accessToken,
                refreshToken = refreshToken.Token,
                user = new { user.Id, user.Username, user.Email, user.Role }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Login");
            return StatusCode(500, new { error = "Server error", detail = ex.Message });
        }
    }

    // =====================================================================
    // ACCESS TOKEN
    // =====================================================================
    private string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim("uid", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var creds = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // =====================================================================
    // REFRESH TOKEN (helper)
    // =====================================================================
    private RefreshToken GenerateRefreshToken(User user)
    {
        return new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            Expires = DateTime.UtcNow.AddDays(30),
            UserId = user.Id,
            User = user
        };
    }

    // =====================================================================
    // REFRESH ENDPOINT
    // =====================================================================
    public class RefreshRequest
    {
        public string? RefreshToken { get; set; }
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] object payload)
    {
        try
        {
            string? token = null;

            // Try to bind either raw string or { refreshToken: "..." }
            if (payload is null) return BadRequest(new { error = "Missing refresh token" });

            // payload arrives as JsonElement in minimal apis / system.text.json scenario
            // We'll attempt to extract string safely
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(payload);
                // attempt to parse as json object
                var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    token = doc.RootElement.GetString();
                }
                else if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("refreshToken", out var prop) && prop.ValueKind == System.Text.Json.JsonValueKind.String)
                        token = prop.GetString();
                    else if (doc.RootElement.TryGetProperty("token", out var prop2) && prop2.ValueKind == System.Text.Json.JsonValueKind.String)
                        token = prop2.GetString();
                }
            }
            catch
            {
                // fallback - try payload.ToString()
                token = payload.ToString();
            }

            if (string.IsNullOrWhiteSpace(token))
                return BadRequest(new { error = "Invalid refresh token payload." });

            var stored = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token && !r.IsRevoked);

            if (stored == null || stored.Expires < DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token invalid or expired");
                return Unauthorized(new { error = "Invalid refresh token." });
            }

            var user = await _db.Users.FindAsync(stored.UserId);
            if (user == null) return Unauthorized(new { error = "Invalid refresh token." });

            // revoke old
            stored.IsRevoked = true;

            var newAccess = GenerateAccessToken(user);
            var newRefresh = GenerateRefreshToken(user);

            _db.RefreshTokens.Add(newRefresh);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                accessToken = newAccess,
                refreshToken = newRefresh.Token
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RefreshToken");
            return StatusCode(500, new { error = "Server error", detail = ex.Message });
        }
    }
}

// DTOs
public record RegisterDto(string Username, string Email, string Password, string? Role);
public record LoginDto(string? Email, string? Username, string Password);
