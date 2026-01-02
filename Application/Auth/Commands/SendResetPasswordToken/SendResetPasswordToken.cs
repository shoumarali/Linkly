using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.SendResetPasswordToken;

public class SendResetPasswordTokenCommand : IRequest<ApiResponseDto<object>>
{
    public string Email { get; set; } = null!;
}

public class SendResetPasswordTokenCommandHandler (
    IIdentityService identityService,
    IBackgroundEmailSender emailSender
    ): IRequestHandler<SendResetPasswordTokenCommand, ApiResponseDto<object>>
{
    
    private readonly IIdentityService _identityService = identityService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;
    
    public async Task<ApiResponseDto<object>> Handle(SendResetPasswordTokenCommand request, CancellationToken cancellationToken)
    {
        var (username, token) = await _identityService.GeneratePasswordResetToken(request.Email); 
        var email = _emailSender.EmailResetPasswordTokenHtml(username, request.Email, token); 
        _emailSender.SendEmailFireAndForget(request.Email, "Reset Password", email);
        
        return ApiResponseDto<object>.SuccessResponse(message: "If the email is registered, a password reset link has been sent.");
        
    }
}
