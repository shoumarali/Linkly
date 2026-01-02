using Application.Common.Dtos;
using Application.Common.Jwt;
using MediatR;

namespace Application.Auth.Commands.Logout;

public class LogoutUserCommand : IRequest<ApiResponseDto<object>>
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
}

public class LogoutUserCommandHandler(
    ITokenService tokenService
    ) : IRequestHandler<LogoutUserCommand, ApiResponseDto<object>>
{
    
    private readonly ITokenService _tokenService = tokenService;
    
    public async Task<ApiResponseDto<object>> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _tokenService.ValidateRefreshTokenAsync(request.RefreshToken); 
        var (jwtId, userId) = _tokenService.ValidateAccessToken(request.AccessToken); 
        await _tokenService.RevokeRefreshTokenAsync(refreshToken, jwtId, userId); 
        return ApiResponseDto<object>.SuccessResponse(message:"Successfully logged out");
    }
}