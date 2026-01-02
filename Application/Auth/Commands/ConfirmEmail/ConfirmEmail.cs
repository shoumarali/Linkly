using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.ConfirmEmail;

public class ConfirmEmailCommand : IRequest<ApiResponseDto<object>>
{
    public string UserId { get; set; } = null!;
    public string Token { get; set; } = null!;
}

public class ConfirmEmailCommandHandler(
    IIdentityService identityService
    ) : IRequestHandler<ConfirmEmailCommand, ApiResponseDto<object>>
{
    private readonly IIdentityService _identityService = identityService;
    public async Task<ApiResponseDto<object>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        await _identityService.ConfirmEmailAsync(request.UserId, request.Token); 
        return ApiResponseDto<object>.SuccessResponse(message:"Email Confirmed Successfully");
    }
}