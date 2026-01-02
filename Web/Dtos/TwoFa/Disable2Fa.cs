using System.ComponentModel.DataAnnotations;

namespace Web.Dtos.TwoFa;

public class Disable2Fa
{
    [Required]
    public string Otp { get; set; } = null!;
}