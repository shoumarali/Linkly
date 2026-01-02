using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Jwt;
using Domain.Enums;
using MediatR;

namespace Application.Auth.Commands.Verify2Fa;

public class Verify2FaCommand : IRequest<ApiResponseDto<JwtTokenResponseDto>>
{
    public string Otp { get; set; }
    
}

public class Verify2FaCommandHandler (
    ITokenService tokenService,
    IIdentityService identityService,
    ITwoFactorAuthService twoFactorAuthService
    ): IRequestHandler<Verify2FaCommand, ApiResponseDto<JwtTokenResponseDto>>
{

    private readonly ITokenService _tokenService = tokenService;
    private readonly IIdentityService _identityService = identityService;
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    
    public async Task<ApiResponseDto<JwtTokenResponseDto>> Handle(Verify2FaCommand request, CancellationToken cancellationToken)
    {
        
            var userId = await _twoFactorAuthService.Verify2FaCodeAsync(request.Otp, OtpPurpose.Login);
            var user =await _identityService.FindByIdAsync(userId);
            var (jwtId, token) = _tokenService.GenerateAccessToken(user);
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user.Id, jwtId);
            
            var tokenResponse = new JwtTokenResponseDto
            {
                AccessToken = token,     
                RefreshToken = refreshToken,
                ResponseType = "JwtTokens",
            };
        
            return ApiResponseDto<JwtTokenResponseDto>.SuccessResponse(message: "Success",data: tokenResponse);
        
    }
}
