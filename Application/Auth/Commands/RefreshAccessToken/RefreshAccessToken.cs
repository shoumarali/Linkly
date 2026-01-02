using Application.Common.Dtos;
using Application.Common.Jwt;
using MediatR;

namespace Application.Auth.Commands.RefreshAccessToken;

public class RefreshAccessTokenCommand : IRequest<ApiResponseDto<RequestRenewAccessTokenDto>>
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
}

public class RefreshTokenHandler (ITokenService tokenService): IRequestHandler<RefreshAccessTokenCommand, ApiResponseDto<RequestRenewAccessTokenDto>>
{
    private readonly ITokenService _tokenService = tokenService;
    public async Task<ApiResponseDto<RequestRenewAccessTokenDto>> Handle(RefreshAccessTokenCommand request, CancellationToken cancellationToken)
    { 
        var (jwtId, userId) =_tokenService.ValidateAccessToken(request.AccessToken); 
        var refreshToken =await _tokenService.ValidateRefreshTokenAsync(request.RefreshToken); 
        var renewedAccessToken = await _tokenService.RenewAccessToken(jwtId, userId, refreshToken);
        
        return ApiResponseDto<RequestRenewAccessTokenDto>.SuccessResponse(data: new RequestRenewAccessTokenDto
        {
            ResponseType = "Access Token",
            AccessToken = renewedAccessToken
        }, message: "Success");
        
    }
}
