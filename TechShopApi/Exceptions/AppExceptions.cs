namespace TechShopApi.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }

    protected AppException(string message, int statusCode, string title)
        : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with ID '{key}' was not found.", StatusCodes.Status404NotFound, "Resource Not Found")
    {
    }
}

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message)
        : base(message, StatusCodes.Status400BadRequest, "Business Rule Violation")
    {
    }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message)
        : base(message, StatusCodes.Status403Forbidden, "Access Denied")
    {
    }
}

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, StatusCodes.Status409Conflict, "Resource Conflict")
    {
    }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Invalid email or password.")
        : base(message, StatusCodes.Status401Unauthorized, "Unauthorized")
    {
    }
}
