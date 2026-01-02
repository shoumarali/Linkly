using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class UserRegistrationDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
    
    [Required]
    [Compare("Password",ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; }
}