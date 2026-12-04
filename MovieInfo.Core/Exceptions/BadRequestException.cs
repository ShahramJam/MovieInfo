namespace MovieInfo.Core.Exceptions;

public sealed class BadRequestException(string message) : ApiException(message);
