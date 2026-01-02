using Application.Common.Dtos;
using Application.Common.Dtos.UserResponseDto;
using Application.Common.Interfaces;
using Domain.Dtos;
using MediatR;

namespace Application.Auth.Commands.Register;

public class RegisterUserCommand : IRequest<ApiResponseDto<RegistrationResponseDto>>
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RegisterUserCommandHandler (
    IIdentityService identityService,
    IBackgroundEmailSender  emailSender
    )
    : IRequestHandler<RegisterUserCommand, ApiResponseDto<RegistrationResponseDto>>
{
    private readonly IIdentityService _identityService =  identityService;
    private readonly IBackgroundEmailSender _emailSender = emailSender;

    public async Task<ApiResponseDto<RegistrationResponseDto>> Handle(
        RegisterUserCommand request, CancellationToken cancellationToken)
    {
        await _identityService.EmailExistAsync(request.Email);
        var createdUser = await _identityService.CreateUserAsync(
                request.Email,
                request.Password,
                "User"
            );
        var token = await _identityService.GenerateEmailConfirmationLinkAsync(createdUser.Id,"http://localhost:5257/api/auth");
            _emailSender.SendEmailFireAndForget(to: createdUser.Email, subject: "User created", htmlMessage: _emailSender.EmailConfirmationLinkHtml(createdUser.Username, token));
            
        return ApiResponseDto<RegistrationResponseDto>.SuccessResponse(
                new RegistrationResponseDto
                {
                    Email = createdUser.Email,
                },"User created successfully!"
            );
    }
}
