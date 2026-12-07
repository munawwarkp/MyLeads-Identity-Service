using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyLeads.Identity.Application.Interfaces;
using MyLeads.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Jwt
{
    public class JwtTokenService (
        IOptions<JwtOption> jwtOptions): ITokenService
    {
        private readonly JwtOption _jwtOptions = jwtOptions.Value;

        public string GenerateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_jwtOptions.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),

                new Claim("TokenType", "Authentication")
            };

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationInMinutes),
                signingCredentials: credentials);

            var tokenHandler = new JwtSecurityTokenHandler();

            return tokenHandler.WriteToken(token);
        }

        public string GenerateCompanyAccessToken(
            User user,
            Guid companyId,
            Guid roleId)
        {
            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_jwtOptions.SecretKey));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),

                new Claim("CompanyId", companyId.ToString()),
                new Claim("RoleId", roleId.ToString()),
                new Claim("TokenType", "CompanyAccess")
            };

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _jwtOptions.ExpirationInMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
