using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Domain.Entities;

namespace Service.Abstractions
{
    public interface ITokenService
    {
        SigningCredentials GetSigningCredentials();

        Task<List<Claim>> GetClaims(Account account);

        JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims);

        string GenerateRefreshToken();

        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
