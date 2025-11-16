using System.Net;
using static System.Net.HttpStatusCode;

namespace Core.Errors;

public class ServerException : Exception
{
    public HttpStatusCode Status { get; }
    public ErrorCodes Code { get; }
    public ServerException(HttpStatusCode status, string message, ErrorCodes code = ErrorCodes.Unknown) : base(message)
    {
        Status = status;
        Code = code;
    }
}

public class InternalServerErrorException : ServerException
{
    public InternalServerErrorException(string message = "Something went wrong!", ErrorCodes code = ErrorCodes.Unknown) : base(InternalServerError, message, code)
    {
    }
}

public class ForbiddenException : ServerException
{
    public ForbiddenException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(Forbidden, message, code)
    {
    }
}

public class BadRequestException : ServerException
{
    public BadRequestException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(BadRequest, message, code)
    {
    }
}

public class UnauthorizedException : ServerException
{
    public UnauthorizedException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(Unauthorized, message, code)
    {
    }
}

public class NotFoundException : ServerException
{
    public NotFoundException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(NotFound, message, code)
    {
    }
}

public class ServiceUnavailableException : ServerException
{
    public ServiceUnavailableException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(ServiceUnavailable, message, code)
    {
    }
}

public class ConflictException : ServerException
{
    public ConflictException(string message, ErrorCodes code = ErrorCodes.Unknown) : base(Conflict, message, code)
    {
    }
}