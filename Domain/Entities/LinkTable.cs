namespace Domain.Entities;

public class LinkTable
{
    
    public int Id { get; set; }
    public string Url { get; set; }
    public string ShortUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public string UserId { get; set; }
    
}