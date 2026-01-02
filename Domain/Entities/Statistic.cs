namespace Domain.Entities;

public class Statistic
{
    public int Id { get; set; }
    public bool IsActive  { get; set; }
    public int ClickCount { get; set; }
    public DateOnly LastAccessed { get; set; }

    public int LinkId { get; set; }
}