using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PV_API.Data.Interface;
using PV_API.DTOs.Usuario;

namespace PV_API.Data.Repositories
{
    public class JWTRepository : IJWTRepository
    {
        private readonly IConfiguration _configuration;

        public JWTRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerarToken(UsuarioDTO usuario)
        {
            var jwtKey = _configuration["Jwt:Key"]!;
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.id.ToString()),
                new Claim("id", usuario.id.ToString()),
                new Claim("rol", usuario.rol ?? string.Empty),
                new Claim(ClaimTypes.Role, usuario.rol ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}