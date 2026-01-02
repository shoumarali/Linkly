using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.ResendDisbale2FaOtp;

public class ResendDisable2FaOtpCommand : IRequest<ApiResponseDto<object>>
{
    
}

public class ResendDisable2FaOtpCommandHandler(
    ITwoFactorAuthService  twoFactorAuthService,
    IBackgroundEmailSender emailSender,
    IIdentityService identityService
    ) : IRequestHandler<ResendDisable2FaOtpCommand, ApiResponseDto<object>>
{
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;
    private readonly IIdentityService _identityService = identityService;
    
    public async Task<ApiResponseDto<object>> Handle(ResendDisable2FaOtpCommand request, CancellationToken cancellationToken)
    {
      
            var otp = await _twoFactorAuthService.GenerateAndStoreDisable2FaOtp();
            var user = await _identityService.GetLoggedInUser();
            
            _emailSender.SendEmailFireAndForget(
                to: user.Email,
                subject: "Your One-Time Password (OTP) for disabling 2fa",
                htmlMessage: _emailSender.EmailOtpVerificationHtml(user.Username,user.Email, otp));
            return ApiResponseDto<object>.SuccessResponse(message: "Please check your email for the OTP.");
    }
}