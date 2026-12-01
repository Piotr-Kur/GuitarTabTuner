namespace GuitarTabApp.Core;

public interface ITabParser
{
    Song Parse(string rawContent);
}