namespace Domain.Entities;

public class UserOtp
{
    public int Id { get; set; }
    public string OtpHash { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsUsed { get; set; }
    public string UserId { get; set; }
    public string Purpose { get; set; }
}