using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Jwt;
using Domain.Enums;
using MediatR;

namespace Application.Auth.Commands.ResendOtp2Fa;

public class ResendOtp2FaCommand: IRequest<ApiResponseDto<object>>
{
    public string OtpRequestToken { get; set; } = null!;
}

public class ResendOtp2FaCommandHandler(
    ITokenService tokenService,
    ITwoFactorAuthService twoFactorAuthService,
    IBackgroundEmailSender emailSender,
    IIdentityService  identityService
    ) : IRequestHandler<ResendOtp2FaCommand, ApiResponseDto<object>>
{
    private readonly ITokenService _tokenService = tokenService;
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;
    private readonly IIdentityService _identityService = identityService;
    
    public async Task<ApiResponseDto<object>> Handle(ResendOtp2FaCommand request, CancellationToken cancellationToken)
    {
      
            var tokenValid = await _tokenService.ValidateOtpResendTokenAsync(request.OtpRequestToken);
            var user = await _identityService.FindByIdAsync(tokenValid.UserId);
            var otp = await _twoFactorAuthService.GenerateAndStoreOtp(user.Id, OtpPurpose.Login);
            
            _emailSender.SendEmailFireAndForget(
                to: user.Email,
                subject: "Your One-Time Password (OTP) for Login",
                htmlMessage: _emailSender.EmailOtpVerificationHtml(user.Username,user.Email, otp));
            
            return ApiResponseDto<object>.SuccessResponse(message: "Please check your email for the OTP.", data: null);
        
    }
}