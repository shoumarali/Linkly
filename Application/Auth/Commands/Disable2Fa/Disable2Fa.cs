using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.Disable2Fa;

public class Disable2FaCommand : IRequest<ApiResponseDto<object>>
{
    public string Otp { get; set; } = null!;
}

public class Disable2FaCommandHandler(
    ITwoFactorAuthService twoFactorAuthService
    ) : IRequestHandler<Disable2FaCommand, ApiResponseDto<object>>
{
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    public async Task<ApiResponseDto<object>> Handle(Disable2FaCommand request, CancellationToken cancellationToken)
    {
        await _twoFactorAuthService.Disable2FaAsync(request.Otp);
        return ApiResponseDto<object>.SuccessResponse(message: "2Fa disabled successfully", data: null);
    }
}