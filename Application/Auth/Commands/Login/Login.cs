using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Jwt;
using Domain.Enums;
using MediatR;

namespace Application.Auth.Commands.Login;

public class LoginCommand : IRequest<IApiResponseDto<TokenResponseDto>>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginCommandHandler(
    IIdentityService identityService,
    ITokenService tokenService,
    ITwoFactorAuthService twoFactorAuthService,
    IBackgroundEmailSender emailSender
) : IRequestHandler<LoginCommand, IApiResponseDto<TokenResponseDto>>
{
    private readonly IIdentityService _identityService = identityService;
    private readonly ITokenService _tokenService = tokenService;
    private readonly ITwoFactorAuthService _twoFactorAuthService = twoFactorAuthService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;
    
    public async Task<IApiResponseDto<TokenResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.UserLogin(email: request.Email, password: request.Password);
        
        if (user.Is2FAEnabled)
        {
            var otpToken = await _tokenService.GenerateOtpResendTokenAsync(user.Id);
            var otp = await _twoFactorAuthService.GenerateAndStoreOtp(user.Id, OtpPurpose.Login);

            _emailSender.SendEmailFireAndForget(
                to: user.Email,
                subject: "Your One-Time Password (OTP) for Login",
                htmlMessage: _emailSender.EmailOtpVerificationHtml(user.Username, user.Email, otp));

            var otpResponse = new OtpRequiredResponseDto
            {
                ResponseType = "OtpRequired",
                RequestOtpToken = otpToken
            };

            return ApiResponseDto<OtpRequiredResponseDto>.SuccessResponse(
                message: "Two-factor authentication required. Please check your email for the OTP.",
                data: otpResponse);
        }
        
        var (jwtId, token) = _tokenService.GenerateAccessToken(user);
        var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user.Id, jwtId);

        var jwtResponse = new JwtTokenResponseDto
        {
            ResponseType = "JwtTokens",
            AccessToken = token,
            RefreshToken = refreshToken
        };

        return ApiResponseDto<JwtTokenResponseDto>.SuccessResponse(
            message: "Success",
            data: jwtResponse);
    }
}
