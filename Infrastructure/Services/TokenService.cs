using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common.Exceptions;
using Application.Common.Jwt;
using Domain.Dtos;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class TokenService(
    JwtSettings jwtSettings,
    IRefreshTokenRepo refreshTokenRepo,
    UserManager<ApplicationUser> userManager,
    IOtpRequestTokenRepo otpRequestTokenRepo
    ) : ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtSettings;
    private readonly IRefreshTokenRepo _refreshTokenRepo = refreshTokenRepo;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IOtpRequestTokenRepo _otpRequestTokenRepo = otpRequestTokenRepo;

    public (string jwtId, string accessToken) GenerateAccessToken(UserDto user)
    {
        var jwtId = Guid.NewGuid().ToString();
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, jwtId),
            new Claim(JwtRegisteredClaimNames.Name, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
        };

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: creds
        );
        
        return (jwtId, new JwtSecurityTokenHandler().WriteToken(token));
    }

    public (string jwtId, string userId) ValidateAccessToken(string token, bool validateLifetime = false)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        if (!tokenHandler.CanReadToken(token))
            throw new TokenException("Invalid token format");
        
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
            ValidateIssuer = true,
            ValidIssuer = _jwtSettings.Issuer,
            ValidateAudience = false,
            ValidAudience = _jwtSettings.Audience,
            ValidateLifetime = validateLifetime,
            ClockSkew = TimeSpan.FromMinutes(5),
        };

        try
        { 
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            
            if (securityToken is not JwtSecurityToken jwtToken ||
                !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new TokenException("Invalid token algorithm");
            }
            
            var jwtId = jwtToken.Claims.FirstOrDefault(c => c.Type == "jti")?.Value;
            var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            
            if (string.IsNullOrWhiteSpace(jwtId) || string.IsNullOrWhiteSpace(userId))
                throw new TokenException("Token missing required claims: jti or sub");

            return (jwtId, userId);
        }
        catch (SecurityTokenExpiredException)
        {
            throw new TokenException("Token has expired");
        }
        catch (SecurityTokenInvalidSignatureException)
        {
            throw new TokenException("Invalid token signature");
        }
        catch (SecurityTokenException ex)
        {
            throw new TokenException($"Token validation failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new TokenException($"Unexpected error validating token: {ex.Message}");
        }
    }

    public async Task<string> RenewAccessToken(string jwtId, string userId, RefreshToken refreshToken)
    {
        if (jwtId != refreshToken.JwtId || userId != refreshToken.UserId)
            throw new TokenException("Invalid refresh token");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User not found");
            
        var roles = await _userManager.GetRolesAsync(user);
        var userDto = new UserDto
        {
            Username = user.UserName!,
            Email = user.Email!,
            Id = user.Id,
            Roles = roles.ToArray()
        };
        
        var newToken = GenerateAccessToken(userDto);
        refreshToken.JwtId = newToken.jwtId;
        refreshToken.UpdatedAtUtc = DateTime.UtcNow;
        
        await _refreshTokenRepo.UpdateAsync(refreshToken);

        return newToken.accessToken;
    }

    public async Task<string> GenerateRefreshTokenAsync(string userId, string jwtId)
    {
        var token = Guid.NewGuid().ToString();
        var refreshToken = new RefreshToken
        {
            Token = token,
            Invalidated = false,
            UserId = userId,
            JwtId = jwtId,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
        };
        
        await _refreshTokenRepo.AddAsync(refreshToken);
        return token;
    }

    public async Task<RefreshToken> ValidateRefreshTokenAsync(string refreshToken)
    {
        var tokenRecord = await _refreshTokenRepo.GetByTokenAsync(refreshToken);
        
        if (tokenRecord == null)
            throw new TokenException("Invalid refresh token");
            
        if (tokenRecord.Invalidated)
            throw new TokenException("Refresh token has been revoked");
            
        if (tokenRecord.ExpiryDate < DateTime.UtcNow)
            throw new TokenException("Refresh token has expired");
        
        return tokenRecord;
    }

    public async Task RevokeAllRefreshTokensAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User not found");
            
        await _refreshTokenRepo.InvalidateAllByUserIdAsync(userId);
    }

    public async Task RevokeRefreshTokenAsync(RefreshToken refreshToken, string jwtId, string userId)
    {
        if (refreshToken.JwtId != jwtId || refreshToken.UserId != userId)
            throw new TokenException("Invalid refresh token");

        refreshToken.Invalidated = true;
        refreshToken.RevokedAtUtc = DateTime.UtcNow;
        
        await _refreshTokenRepo.UpdateAsync(refreshToken);
    }

    public async Task<string> GenerateOtpResendTokenAsync(string userId)
    {
        var token = Guid.NewGuid().ToString();
        
        var otpRequestToken = new OtpRequestToken
        {
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10),
            UserId = userId,
            Token = token
        };
        
        await _otpRequestTokenRepo.AddTokenAsync(otpRequestToken);
        await _otpRequestTokenRepo.SaveChangesAsync(CancellationToken.None);

        return token;
    }

    public async Task<OtpRequestToken> ValidateOtpResendTokenAsync(string token)
    {
        var otpRequestToken = await _otpRequestTokenRepo.GetTokenAsync(token);
    
        if (otpRequestToken == null)
            throw new TokenException("Invalid OTP token");
    
        if (otpRequestToken.ExpiresAtUtc < DateTime.UtcNow)
            throw new TokenException("OTP token has expired");
    
        if (otpRequestToken.ResendCount >= otpRequestToken.MaxResends)
            throw new BusinessRuleException($"Maximum resend attempts ({otpRequestToken.MaxResends}) exceeded");
    
        otpRequestToken.ResendCount++;
        await _otpRequestTokenRepo.UpdateTokenAsync(otpRequestToken);
        await _otpRequestTokenRepo.SaveChangesAsync(CancellationToken.None);
    
        return otpRequestToken;
    }
}