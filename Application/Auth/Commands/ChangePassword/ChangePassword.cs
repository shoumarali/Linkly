using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.ChangePassword;

public class ChangePasswordCommand : IRequest<ApiResponseDto<object>>
{
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}

public class ChangePasswordCommandHandler (IIdentityService identityService): IRequestHandler<ChangePasswordCommand, ApiResponseDto<object>>
{
    private readonly IIdentityService _identityService = identityService;
    
    public async Task<ApiResponseDto<object>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await _identityService.ChangePassword(request.CurrentPassword, request.NewPassword); 
        return ApiResponseDto<object>.SuccessResponse(message:"Password changed successfully");
    }
}