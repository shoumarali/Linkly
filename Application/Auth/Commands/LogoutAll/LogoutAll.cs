using Application.Common.Dtos;
using Application.Common.Jwt;
using MediatR;

namespace Application.Auth.Commands.LogoutAll;

public class LogoutAllCommand : IRequest<ApiResponseDto<object>>
{
    public string AccessToken { get; set; }
}

public class LogoutAllCommandHandler (ITokenService tokenService): IRequestHandler<LogoutAllCommand, ApiResponseDto<object>>
{
    private readonly ITokenService _tokenService = tokenService;
    public async Task<ApiResponseDto<object>> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
    {
        
        var (_, userId) = _tokenService.ValidateAccessToken(request.AccessToken, true); 
        await _tokenService.RevokeAllRefreshTokensAsync(userId);
        
        return ApiResponseDto<object>.SuccessResponse(message: "Successfully revoked all sessions");
    }
}