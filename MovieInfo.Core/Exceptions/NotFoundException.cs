namespace MovieInfo.Core.Exceptions;

public sealed class NotFoundException(string message) : ApiException(message);
