using System.ComponentModel.DataAnnotations;

namespace Web.Dtos.Auth;

public record ConfirmEmailDto
{
    [Required(ErrorMessage = "User ID is required")]
    public string UserId { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Token is required")]
    public string Token { get; init; } = string.Empty;
}