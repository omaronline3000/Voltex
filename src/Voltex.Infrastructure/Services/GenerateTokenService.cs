using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Services;

namespace Voltex.Infrastructure.Services
{
    public class GenerateTokenService : IGenerateTokenService
    {
        private readonly IConfiguration _configuration;
        public GenerateTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string CreateAndGetToken(AppUser user, List<string>? roles)
        {
            // Claims
            List<Claim> Claims = new();
            Claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            Claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            Claims.Add(new Claim(ClaimTypes.Email, user.Email!));
            Claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            //Adding Roles
            roles ??= [];
            foreach(var role in roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Verfication requirements
            SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]!)
                );


            SigningCredentials cred = new SigningCredentials(
                algorithm: SecurityAlgorithms.HmacSha256,
                key: key
                );


            // Token Creation
            JwtSecurityToken jwt = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: Claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JWT:AccessTokenExpirationPeriod"]!)),
                signingCredentials: cred

                );

            // Generate and Return the Token
            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return token;
        }

        public RefreshToken GenerateRefreshToken()
        {
            var token = RandomNumberGenerator.GetBytes(32);

            var Token = new RefreshToken()
            {
                Token = Convert.ToBase64String(token),
                ExpiresAt = DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:RefreshTokenExpirationPeriod"]!))
            };
            return Token;
        }
    }
}
