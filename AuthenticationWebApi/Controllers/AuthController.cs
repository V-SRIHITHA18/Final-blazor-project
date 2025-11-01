using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace AuthenticationWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpGet("{userName}/{role}/{secretKey}")]
        public string GetToken(string userName, string role, string secretKey)
        {
            var securityKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials=new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);
            Claim[] claims = new[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role),

            };
            var token = new JwtSecurityToken(
                issuer: "https: //www.srihitha.com",
                audience: "https: //www.srihitha.com",
                expires: DateTime.Now.AddMinutes(38),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
