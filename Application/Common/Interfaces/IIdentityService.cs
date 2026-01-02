using Domain.Dtos;

namespace Application.Common.Interfaces;

public interface IIdentityService 
{
    Task<UserDto> FindByEmailAsync(string email);
    Task EmailExistAsync(string email);
    Task<UserDto> FindByIdAsync(string id);
    Task<UserDto> CreateUserAsync(string email, string password, string roleName);

    Task<UserDto> UserLogin(string email, string password);

    Task<UserDto> GetLoggedInUser();

    Task ChangePassword(string currentPassword, string newPassword);
    
    Task<string> GenerateEmailConfirmationLinkAsync(string userId, string frontendBaseUrl);
    Task<bool> ConfirmEmailAsync(string userId, string token);
    
    Task<(string username, string token)> GeneratePasswordResetToken(string email);
    
    Task ResetPasswordAsync(string email, string token, string newPassword);

    
    Task DeleteUser(string password);
}