using System;

namespace MovieInfo.Core.Exceptions;

public abstract class ApiException(string message) : Exception(message);
