using JTWAuthenticate.Configs;
using JTWAuthenticate.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JTWAuthenticate.Controllers;

[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtConfig _jwtConfig;

    public AuthController(IOptions<JwtConfig> jwtConfig) {
        _jwtConfig = jwtConfig.Value;
    }

    [HttpPost("token")]
    public IActionResult token([FromBody] UserLogin UserLogin) {
        if (UserLogin.UserName.Equals("user") && UserLogin.Password.Equals("123")) {

            var token = GenerateJwtToken();
            return Ok(token);
        }

        return Unauthorized();
    }

    private string GenerateJwtToken()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: new[] {
                new Claim(JwtRegisteredClaimNames.Sub, "user"),
                //more claims
            },
            expires: DateTime.Now.AddMinutes(_jwtConfig.ExpirationInMinutes),
            signingCredentials: creds
            );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


}
