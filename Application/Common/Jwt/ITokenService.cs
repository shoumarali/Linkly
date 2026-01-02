using Domain.Dtos;
using Domain.Entities;

namespace Application.Common.Jwt;

public interface ITokenService
{
    (string jwtId, string accessToken) GenerateAccessToken(UserDto user);
    (string jwtId, string userId) ValidateAccessToken(string token, bool validateLifetime = false);
    Task<string> RenewAccessToken(string jwtId, string userId, RefreshToken  refreshToken);
    Task<string> GenerateRefreshTokenAsync(string userId, string jwtId);
    Task<RefreshToken> ValidateRefreshTokenAsync(string refreshToken);
    Task RevokeAllRefreshTokensAsync(string userId);
    Task RevokeRefreshTokenAsync(RefreshToken refreshToken, string jwtId, string userId);
    Task<string> GenerateOtpResendTokenAsync(string userId);
    public Task<OtpRequestToken> ValidateOtpResendTokenAsync(string token);

    // Task<string> RotateRefreshTokenAsync(string currentRefreshToken, string ipAddress);
    // Task<List<RefreshTokenInfo>> GetUserRefreshTokensAsync(string userId);
}