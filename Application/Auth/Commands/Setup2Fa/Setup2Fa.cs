using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.Setup2Fa;

public class Setup2FaCommand : IRequest<ApiResponseDto<object>>
{
    public string Password { get; set; } = null!;
    
}

public class Setup2FaCommandHandler(
    ITwoFactorAuthService twoFactorAuthService 
        ) : IRequestHandler<Setup2FaCommand, ApiResponseDto<object>>
{
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    
    public async Task<ApiResponseDto<object>> Handle(Setup2FaCommand request, CancellationToken cancellationToken)
    {
            await _twoFactorAuthService.Enable2FaAsync(request.Password);
            return ApiResponseDto<object>.SuccessResponse(message: "2fa enabled successfully");
    }
}