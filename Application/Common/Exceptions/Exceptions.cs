namespace Application.Common.Exceptions;

public abstract class AppException: Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; set; }

    protected AppException(string message, int statusCode, string errorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode ?? GetType().Name.Replace("Exception", "");
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message = "Resource not found") 
        : base(message, 404, "NOT_FOUND") { }
}

public class ValidationException : AppException
{
    public ValidationException(string message = "Validation failed") 
        : base(message, 400, "VALIDATION_ERROR") { }
}

public class ConflictException : AppException
{
    public ConflictException(string message = "Resource conflict") 
        : base(message, 409, "CONFLICT") { }
}

public class AuthenticationException : AppException
{
    public AuthenticationException(string message = "Authentication required") 
        : base(message, 401, "AUTHENTICATION_ERROR") { }
}

public class AuthorizationException : AppException
{
    public AuthorizationException(string message = "Insufficient permissions") 
        : base(message, 403, "AUTHORIZATION_ERROR") { }
}

public class InvalidCredentialsException : AuthenticationException
{
    public InvalidCredentialsException(string message = "Invalid credentials") 
        : base(message)
    {
        ErrorCode = "INVALID_CREDENTIALS";
    }
}

public class EmailNotConfirmedException : AuthenticationException
{
    public EmailNotConfirmedException(string message = "Email not confirmed") 
        : base(message)
    {
        ErrorCode = "EMAIL_NOT_CONFIRMED";
    }
}

public class TokenException : AuthenticationException
{
    public TokenException(string message = "Token error") 
        : base(message)
    {
        ErrorCode = "TOKEN_ERROR";
    }
}

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message = "Business rule violation") 
        : base(message, 400, "BUSINESS_RULE_ERROR") { }
}