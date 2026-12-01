namespace GuitarTabApp.Core;

public class TabParseException : Exception
{
    public TabParseException(string message) : base(message) { }
    public TabParseException(string message, Exception innerException) : base(message, innerException) { }
}

public class InvalidTabFormatException : TabParseException
{
    public InvalidTabFormatException(string message) : base(message) { }
}