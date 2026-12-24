namespace SplitMate.Api.Exceptions;

// Services throw these. ExceptionMiddleware turns each one into the matching HTTP status code.
public class BadRequestException(string message) : Exception(message);

public class UnauthorizedException(string message) : Exception(message);

public class ForbiddenException(string message) : Exception(message);

public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);
