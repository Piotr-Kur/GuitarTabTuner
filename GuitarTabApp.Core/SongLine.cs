namespace GuitarTabApp.Core;

public class SongLine
{
    public string? Lyrics { get; private set; }
    public string? Tablature { get; private set; }

    public SongLine(string? lyrics, string? tablature)
    {
        if (string.IsNullOrWhiteSpace(lyrics) && string.IsNullOrWhiteSpace(tablature))
        {
            throw new ArgumentException("Linia musi zawierać tekst lub tabulaturę.");
        }

        Lyrics = lyrics;
        Tablature = tablature;
    }
}