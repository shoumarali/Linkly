namespace Domain.Entities;

public class OtpRequestToken
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string Token { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public int ResendCount { get; set; } = 0; 
    public int MaxResends { get; set; } = 2;  
    
}
