using System.ComponentModel.DataAnnotations;

namespace Web.Dtos.TwoFa;

public class Setup2FaDto
{
    [Required]
    public string Password { get; set; } = null!;
}