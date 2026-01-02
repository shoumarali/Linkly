using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class UserLogoutDto
{
    [Required]
    public string RefreshToken { get; set; }
}