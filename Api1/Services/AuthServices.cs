using Api1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft;
using Api1.Repositories;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace Api1.Services
{
    public class AuthServices
    {
        private readonly IConfiguration _configuration;
        private readonly DataContext db;

        public AuthServices(IConfiguration configuration, DataContext db)
        {
            _configuration = configuration;
            this.db = db;
        }

        public object GenerateToken(userss user)
        {
            var LoginUser = db.userss.SingleOrDefault(x => x.nama == user.nama && x.password == user.password);

            if (LoginUser == null)
            {
                return string.Empty;
            }

            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = GenerateClaims(user),
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = credentials,
            };

            var token = handler.CreateToken(tokenDescriptor);
            var writeToken = handler.WriteToken(token).ToString();

            return new
            {
                status = true,
                token = writeToken
            };
        }

        private static ClaimsIdentity GenerateClaims(userss user)
        {
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim(ClaimTypes.Name, user.nama));

            return claims ;
        }
    }
}
