using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DMS.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DMS.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _config;
    private readonly byte[] _secretBytes;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenLifetimeMinutes;
    private readonly int _refreshTokenLifetimeDays;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;
        var secret = _config["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException("Jwt:Secret must be configured and at least 32 bytes. Set it with dotnet user-secrets in development or the Jwt__Secret environment variable.");
        }

        _secretBytes = Encoding.UTF8.GetBytes(secret);
        _issuer = _config["Jwt:Issuer"] ?? "DentFlowAPI";
        _audience = _config["Jwt:Audience"] ?? "DentFlowSpa";
        _accessTokenLifetimeMinutes = int.TryParse(_config["Jwt:AccessTokenLifetimeMinutes"], out var ttl) ? ttl : 60;
        _refreshTokenLifetimeDays = int.TryParse(_config["Jwt:RefreshTokenLifetimeDays"], out var rttl) ? rttl : 7;
    }

    public TokenPair CreateTokens(int userId, string userName, string email, string fullName, int? branchId, IEnumerable<string> roles, IEnumerable<string> permissions, string? userKey = null, string? branchKey = null)
    {
        var jwtId = Guid.NewGuid().ToString("N");
        var now = DateTime.UtcNow;
        var accessExpiry = now.AddMinutes(_accessTokenLifetimeMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, jwtId),
            new(JwtRegisteredClaimNames.UniqueName, userName),
            new(JwtRegisteredClaimNames.Email, email),
            new("name", fullName),
            new("branch_id", branchId?.ToString() ?? string.Empty)
        };

        if (!string.IsNullOrWhiteSpace(userKey))
        {
            claims.Add(new Claim("user_key", userKey));
        }

        if (!string.IsNullOrWhiteSpace(branchKey))
        {
            claims.Add(new Claim("branch_key", branchKey));
        }

        foreach (var role in roles)
        {
            claims.Add(new(ClaimTypes.Role, role));
        }

        foreach (var perm in permissions)
        {
            claims.Add(new("perm", perm));
        }

        var key = new SymmetricSecurityKey(_secretBytes);
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = accessExpiry,
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = credentials
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        var accessToken = handler.WriteToken(token);

        var refreshToken = GenerateRefreshToken();
        var refreshExpiry = now.AddDays(_refreshTokenLifetimeDays);

        return new TokenPair(accessToken, accessExpiry, refreshToken, refreshExpiry, jwtId);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[32];
        RandomNumberGenerator.Fill(randomBytes);
        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public bool TryGetPrincipalFromExpiredToken(string accessToken, out int userId, out string jwtId)
    {
        userId = 0;
        jwtId = string.Empty;

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(_secretBytes),
            ValidateLifetime = false // deliberately allow expired tokens during refresh rotation
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }

            var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var jti = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

            if (int.TryParse(sub, out userId) && !string.IsNullOrEmpty(jti))
            {
                jwtId = jti;
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }
}
