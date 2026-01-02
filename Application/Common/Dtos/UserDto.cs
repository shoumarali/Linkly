namespace Domain.Dtos;

public class UserDto
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    
    public string[] Roles { get; set; }
    
    public bool Is2FAEnabled { get; set; }
}