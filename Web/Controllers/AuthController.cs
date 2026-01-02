using Application.Auth.Commands.ChangePassword;
using Application.Auth.Commands.ConfirmEmail;
using Application.Auth.Commands.DeleteAccount;
using Application.Auth.Commands.Disable2Fa;
using Application.Auth.Commands.Login;
using Application.Auth.Commands.Logout;
using Application.Auth.Commands.LogoutAll;
using Application.Auth.Commands.RefreshAccessToken;
using Application.Auth.Commands.Register;
using Application.Auth.Commands.ResendDisbale2FaOtp;
using Application.Auth.Commands.ResendOtp2Fa;
using Application.Auth.Commands.ResendVerificationEmail;
using Application.Auth.Commands.ResetPassword;
using Application.Auth.Commands.SendResetPasswordToken;
using Application.Auth.Commands.Setup2Fa;
using Application.Auth.Commands.Verify2Fa;
using Application.Auth.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Dtos;
using Web.Dtos.Auth;
using Web.Dtos.TwoFa;

namespace Web.Controllers;

[ApiController]
[Route("/api/[controller]")]
[Authorize]
public class AuthController(IMediator mediator) : ControllerBase
{
    
    private readonly IMediator _mediator = mediator;
    
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(UserRegistrationDto userRegistrationDto)
    {
        var command = new RegisterUserCommand
        {
            Email = userRegistrationDto.Email,
            Password = userRegistrationDto.Password
        };
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
        
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(UserLoginDto userLogin)
    {
        var command = new LoginCommand
        {
            Email = userLogin.Email,
            Password = userLogin.Password
        };
        var result = await _mediator.Send(command);
        
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(RefreshTokenDto token)
    {
        var accessToken = ExtractAccessToken();
        if(accessToken == null)
            return Unauthorized("Please log in or provide a valid token");
        
        var command = new RefreshAccessTokenCommand
        {
            AccessToken = accessToken,
            RefreshToken = token.RefreshToken
        };
        
        var result = await _mediator.Send(command);
        
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(UserLogoutDto userLogout)
    {
        var accessToken = ExtractAccessToken();
        if(accessToken == null)
            return Unauthorized("Please log in or provide a valid token");
        
        var command = new LogoutUserCommand
        {
            AccessToken = accessToken,
            RefreshToken = userLogout.RefreshToken
        };
        
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
        
    }

    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll()
    {
        var token = ExtractAccessToken();
        if(token == null)
            return Unauthorized("Please log in or provide a valid token");
        var command = new LogoutAllCommand
        {
            AccessToken = token
        };
        var result =await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {

        var query = new GetCurrentUserQuery();
        var result = await _mediator.Send(query);
        return StatusCode(result.StatusCode, result);
        
    }
    
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto request)
    {
        var command = new ChangePasswordCommand
        {
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword
        };
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [AllowAnonymous]
    [HttpPost("resend-verification-email")]
    public async Task<IActionResult> ResendVerificationEmail(ResendVerificationEmailDto resendVerificationEmailDto)
    {
        var command = new ResendVerificationEmailCommand
        {
            Email = resendVerificationEmailDto.Email
        };
        var result =await _mediator.Send(command);
        return  StatusCode(result.StatusCode, result);
    }
    
    [HttpGet("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDto dto)
    {
        var command = new ConfirmEmailCommand
        {
            UserId = dto.UserId,
            Token = dto.Token
        };
        var result =await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPassword)
    {
        var command = new SendResetPasswordTokenCommand
        {
            Email = forgotPassword.Email
        };
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPassword)
    {
        var command = new ResetPasswordCommand
        {
            Email = resetPassword.Email,
            Token = resetPassword.Token,
            NewPassword = resetPassword.NewPassword
        };

        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpDelete("delete-account")]
    public async Task<IActionResult> DeleteAccount(DeleteAccountDto dto)
    {
        var command = new DeleteAccountCommand()
        {
            Password = dto.Password
        };
        var result = await _mediator.Send(command);
        return  StatusCode(result.StatusCode, result);
    }
    
    [HttpPost("2fa-setup")]
    public async Task<IActionResult> SetUp2Fa(Setup2FaDto dto)
    {
        var command = new Setup2FaCommand
        {
            Password = dto.Password
        };
        var result = await _mediator.Send(command);
        
        return  StatusCode(result.StatusCode,result);
    }
    
    [HttpPost("2fa-verify")]
    [AllowAnonymous]
     public async Task<IActionResult> Verify2Fa(Verify2FaDto dto)
     {
         var command = new Verify2FaCommand
         {
             Otp = dto.Otp
         };
         var result = await _mediator.Send(command);
        return  StatusCode(result.StatusCode, result);
    }

     [HttpPost("resend-disable-2fa-otp")]
    public async Task<IActionResult> ResendDisable2FaOtp()
    {
        var command = new ResendDisable2FaOtpCommand();
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
     
    [HttpDelete("2fa-disable")]
    public async Task<IActionResult> Disable2Fa(Disable2Fa dto)
    {
        var command = new Disable2FaCommand
        {
            Otp = dto.Otp
        };
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpPost("2fa-send-otp")]
    public async Task<IActionResult> ResendOtp2Fa(SendOtp2FaDto dto)
    {
        var command = new ResendOtp2FaCommand
        {
            OtpRequestToken = dto.OtpRequestToken
        };
        var result = await _mediator.Send(command);
        return  StatusCode(result.StatusCode, result);
    }
    
    private string? ExtractAccessToken()
    {
        var authHeader = Request.Headers.Authorization.FirstOrDefault();
        var token = authHeader?.StartsWith("Bearer ") == true
            ? authHeader["Bearer ".Length..].Trim()
            : null;

        return token;
    }
}