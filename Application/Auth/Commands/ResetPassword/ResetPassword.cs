using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.ResetPassword;

public class ResetPasswordCommand : IRequest<ApiResponseDto<object>>
{
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}

public class ResetPasswordCommandHandler (IIdentityService identityService): IRequestHandler<ResetPasswordCommand, ApiResponseDto<object>>
{
    private readonly IIdentityService _identityService = identityService;

    public async Task<ApiResponseDto<object>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {

        await _identityService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);
        return ApiResponseDto<object>.SuccessResponse(message: "Password has been reset successfully.");

    }
}