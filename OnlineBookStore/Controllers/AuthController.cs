using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // 🔴 DEMO ONLY (replace with DB check)
        if(request.Email == "admin@gmail.com" && request.Password == "admin")
        {
            var token = GenerateToken("Admin");
            return Ok(new { token, role = "Admin" });
        }

        if(request.Email == "user@gmail.com" && request.Password == "user")
        {
            var token = GenerateToken("User");
            return Ok(new { token, role = "User" });
        }

        return Unauthorized();
    }

    private string GenerateToken(string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_SUPER_SECRET_KEY_123"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequest
{
    public string Email { get; set; } =String.Empty;
    public string Password { get; set; } =string.Empty;
}