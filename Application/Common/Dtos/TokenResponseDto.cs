namespace Application.Common.Dtos;

public abstract class TokenResponseDto
{
    public string ResponseType { get; set; } = null!; 
}

public class JwtTokenResponseDto : TokenResponseDto
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
}

public class OtpRequiredResponseDto : TokenResponseDto
{
    public string RequestOtpToken { get; set; } = null!;
}
public class RequestRenewAccessTokenDto : TokenResponseDto
{
    public string AccessToken { get; set; } = null!;
}
