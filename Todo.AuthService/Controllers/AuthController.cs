using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Todo.AuthService.Data;
using Todo.AuthService.DTOs;
using Todo.AuthService.Models;

namespace Todo.AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public AuthController(AuthDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    // 1. REGISTER ENDPOINT
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim().ToLower();
        
        // Check if username already exists
        var exists = await _dbContext.Users.AnyAsync(u => u.Username == normalizedUsername);
        if (exists)
        {
            return BadRequest(new { Message = "Username is already taken." });
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Username = normalizedUsername,
            Role = dto.Role
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return Ok(new { Message = "User registered successfully!", UserId = user.Id });
    }

    // 2. LOGIN ENDPOINT (No Password Needed)
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim().ToLower();

        // Look up the user by username
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == normalizedUsername);
        if (user == null)
        {
            // If username is not found, reject the login request immediately
            return Unauthorized(new { Message = "Invalid username. Access Denied." });
        }

        // If user is found, generate a signed JWT Token
        var token = GenerateJwtToken(user);

        return Ok(new { 
            Token = token, 
            UserId = user.Id, 
            Username = user.Username, 
            Role = user.Role 
        });
    }

    private string GenerateJwtToken(ApplicationUser user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        
        // We grab our ultra-secure secret key from configuration (or use a local fallback)
        var secretKey = _configuration["JwtSettings:Secret"] ?? "SuperSecretLocalDevelopmentKeyThatIsLongEnoughToWork123!";
        var key = Encoding.ASCII.GetBytes(secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role) // Embeds the role (Admin/User) straight into the token!
            }),
            Expires = DateTime.UtcNow.AddDays(7), // Token lasts 7 days
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}