namespace Nexora.BLL.Exceptions;

/// <summary>
/// Base class for expected errors. The message is returned to the client, so it must not contain internal details.
/// </summary>
public abstract class AppException(string message) : Exception(message);

public class BadRequestException(string message) : AppException(message);

public class UnauthorizedException(string message) : AppException(message);

public class ForbiddenException(string message) : AppException(message);

public class NotFoundException(string message) : AppException(message);

public class ConflictException(string message) : AppException(message);
