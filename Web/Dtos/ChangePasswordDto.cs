using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class ChangePasswordDto
{
        [Required]
        public string CurrentPassword { get; set; } = null!;
        
        [Required]
        public string NewPassword { get; set; } = null!;

        [Required]
        [Compare(nameof(NewPassword), ErrorMessage = "The new password and confirmation do not match.")]
        public string ConfirmedPassword { get; set; } = null!;
}