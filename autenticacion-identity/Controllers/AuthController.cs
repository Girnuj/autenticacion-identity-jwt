using autenticacion_identity.Infra;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace autenticacion_identity.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(UserManager<MyApplicationUser> userManager, IConfiguration conf) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] NewUser user)
        {
            var myApplicationUser = new MyApplicationUser { UserName = user.Name, Email = user.Name };

            var result = await userManager.CreateAsync(myApplicationUser, user.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUser user)
        {
            var myApplicationUser = await userManager.FindByNameAsync(user.Name);
            if (myApplicationUser == null || !await userManager.CheckPasswordAsync(myApplicationUser, user.Password))
            {
                return Unauthorized();
            }

            var token = GenerateToken(myApplicationUser);
   
            return Ok(new { token });
        }

        private string GenerateToken(MyApplicationUser user)
        {
            var claims = new []
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.NameId, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.UserName)
            };

            var keyBytes = Encoding.UTF8.GetBytes(conf["Jwt:Key"]);
            var key = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddHours(2);
            // Implement your token generation logic here
            var token = new JwtSecurityToken(
                issuer: conf["Jwt:Issuer"],
                audience: conf["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

public record NewUser(string Name, string Password);
public record LoginUser(string Name, string Password);
