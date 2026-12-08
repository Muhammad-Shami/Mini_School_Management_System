namespace MiniSchool.Application.Common;


//Jab koi record nahi milta (HTTP 404).
public class NotFoundException : Exception
{
  public NotFoundException(string message) : base(message) { }
}

//Jab data pehle se maujood ho ya business rule toot raha ho (HTTP 409).
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

// Jab user ka diya hua data galat ho (HTTP 400).
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

//Jab login fail ho (HTTP 401).
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}
