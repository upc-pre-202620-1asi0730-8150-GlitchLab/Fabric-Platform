using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Domain.Services;
using Microsoft.IdentityModel.Tokens;

namespace FabricPlatform.API.IAM.Application.Internal.OutboundServices;

public class TokenService(IConfiguration configuration) : ITokenService
{
    private string GetSecret()
    {
        var secret = Environment.GetEnvironmentVariable("JWT_SECRET")
                     ?? configuration["TokenSettings:Secret"]
                     ?? "FabricPlatform_SuperSecretKey_For_JWT_Authentication_2026_Min32Chars!";
        return secret;
    }

    public string GenerateToken(User user)
    {
        var key = Encoding.ASCII.GetBytes(GetSecret());
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Sid, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            ]),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<int?> ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(GetSecret());

        try
        {
            var result = await tokenHandler.ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            });

            if (!result.IsValid) return null;

            var sidClaim = result.ClaimsIdentity.FindFirst(ClaimTypes.Sid);
            return sidClaim != null && int.TryParse(sidClaim.Value, out var userId) ? userId : null;
        }
        catch
        {
            return null;
        }
    }
}