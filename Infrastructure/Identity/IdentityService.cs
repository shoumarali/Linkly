using System.Net;
using System.Security.Claims;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Dtos;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using ValidationException = Application.Common.Exceptions.ValidationException;

namespace Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor contextAccessor,
    ApplicationDbContext context,
    IRefreshTokenRepo refreshTokenRepo
    ) : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDbContext _context = context;
    private readonly IHttpContextAccessor _contextAccessor = contextAccessor;
    private readonly IRefreshTokenRepo _refreshTokenRepo = refreshTokenRepo;

    public async Task EmailExistAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null)
            throw new ConflictException("Email already registered");
    }
    
    public async Task<UserDto> FindByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            throw new NotFoundException("User not found");
            
        return new UserDto
        {
            Email = user.Email!,
            Username = user.UserName!,
            Id = user.Id,
        };
    }

    public async Task<UserDto> FindByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            throw new NotFoundException("User not found");
            
        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto
        {
            Email = user.Email!,
            Username = user.UserName!,
            Id = user.Id,
            Roles = roles.ToArray()
        };
    }

    public async Task<UserDto> CreateUserAsync(string email, string password, string roleName)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var user = new ApplicationUser { Email = email, UserName = email };
            var createResult = await _userManager.CreateAsync(user, password);
            
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync();
                var errorMessage = string.Join(", ", createResult.Errors.Select(e => e.Description));
                throw new ValidationException($"Failed to create user: {errorMessage}");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                var errorMessage = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new BusinessRuleException($"Failed to assign role '{roleName}': {errorMessage}");
            }

            await transaction.CommitAsync();

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                Username = user.UserName!
            };
        }
        catch (Exception ex) when (ex is not ValidationException and not BusinessRuleException)
        {
            await transaction.RollbackAsync();
            throw new BusinessRuleException("Failed to create user due to an unexpected error");
        }
    }

    public async Task<UserDto> UserLogin(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            throw new InvalidCredentialsException();
        
        var checker = await _userManager.CheckPasswordAsync(user, password);
        if (!checker)
            throw new InvalidCredentialsException();
        
        if (!user.EmailConfirmed)
            throw new EmailNotConfirmedException();

        var roles = await _userManager.GetRolesAsync(user);
        
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            Username = user.UserName!,
            Roles = roles.ToArray(),
            Is2FAEnabled = user.TwoFactorEnabled
        };
    }

    public async Task<UserDto> GetLoggedInUser()
    {
        var userId = _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            throw new AuthenticationException("Authentication required");
        
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new AuthenticationException("Invalid session. Please log in again");
        
        var roles = await _userManager.GetRolesAsync(user);
        
        return new UserDto
        {
            Email = user.Email!,
            Username = user.UserName!,
            Id = user.Id,
            Roles = roles.ToArray(),
            Is2FAEnabled = user.TwoFactorEnabled
        };
    }

    public async Task ChangePassword(string currentPassword, string newPassword)
    {
        var userId = _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            throw new AuthenticationException("Authentication required");
        
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new AuthenticationException("Invalid session. Please log in again");
        
        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            var errorMessage = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ValidationException($"Failed to change password: {errorMessage}");
        }
    }

    public async Task<string> GenerateEmailConfirmationLinkAsync(string userId, string frontendBaseUrl)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User not found");
        
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebUtility.UrlEncode(token);
        var confirmationLink = $"{frontendBaseUrl}/confirm-email?userId={userId}&token={encodedToken}";
        
        return confirmationLink;
    }

    public async Task<bool> ConfirmEmailAsync(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User not found");
        
        if (user.EmailConfirmed)
            return true; 
        
        var result = await _userManager.ConfirmEmailAsync(user, token);
        
        if (!result.Succeeded)
        {
            var errorMessage = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new TokenException($"Invalid or expired confirmation token: {errorMessage}");
        }
        
        return true;
    }

    public async Task<(string username, string token)> GeneratePasswordResetToken(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return (string.Empty, string.Empty);
        }
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return (user.UserName!, token);
    }

    public async Task ResetPasswordAsync(string email, string token, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            throw new NotFoundException("User not found");
        
        var updatePasswordResult = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!updatePasswordResult.Succeeded)
        {
            var errorMessage = string.Join(", ", updatePasswordResult.Errors.Select(e => e.Description));
            throw new TokenException($"Invalid or expired reset token: {errorMessage}");
        }
    }

    public async Task DeleteUser(string password)
    {
        var userId = _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            throw new AuthenticationException("Authentication required");
            
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new AuthenticationException("Invalid session. Please log in again");
        
        var validPass = await _userManager.CheckPasswordAsync(user, password);
        if (!validPass)
            throw new InvalidCredentialsException("Current password is incorrect");
        
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _refreshTokenRepo.DeleteAllByUserIdAsync(user.Id);
            
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                await _userManager.RemoveFromRoleAsync(user, role);
            }
            
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                await transaction.RollbackAsync();
                var errorMessage = string.Join(", ", deleteResult.Errors.Select(e => e.Description));
                throw new BusinessRuleException($"Failed to delete user: {errorMessage}");
            }
            
            await transaction.CommitAsync();
        }
        catch (Exception ex) when (ex is not BusinessRuleException)
        {
            await transaction.RollbackAsync();
            throw new BusinessRuleException("Failed to delete user due to an unexpected error");
        }
    }
}