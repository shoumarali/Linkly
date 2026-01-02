using System.ComponentModel.DataAnnotations;

namespace Web.Dtos.TwoFa;

public class SendOtp2FaDto
{
    [Required]
    public string OtpRequestToken { get; set; } = null!;
}