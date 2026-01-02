using System.ComponentModel.DataAnnotations;

namespace Web.Dtos;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; }
    
}