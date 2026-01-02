using Application.Common.Dtos;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Auth.Commands.ResendVerificationEmail;

public class ResendVerificationEmailCommand : IRequest<ApiResponseDto<string>>
{
    public string Email { get; set; } = null!;
}

public class ResendVerificationEmailCommandHandler(
    IIdentityService identityService,
    IBackgroundEmailSender emailSender
    ) : IRequestHandler<ResendVerificationEmailCommand, ApiResponseDto<string>>
{

    private readonly IIdentityService _identityService = identityService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;
    
    public async Task<ApiResponseDto<string>> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.FindByEmailAsync(request.Email); 
        var token = await _identityService.GenerateEmailConfirmationLinkAsync(user.Id,"http://localhost:5257/api/auth");
        
        _emailSender.SendEmailFireAndForget(to: user.Email, subject: "User created", htmlMessage: _emailSender.EmailConfirmationLinkHtml(user.Username, token));
            return ApiResponseDto<string>.SuccessResponse(data: user.Email, message:"Please check your email");
            
    }
}