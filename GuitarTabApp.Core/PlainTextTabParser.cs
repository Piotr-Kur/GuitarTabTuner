namespace GuitarTabApp.Core;

public class PlainTextTabParser : ITabParser
{
    public Song Parse(string rawContent)
    {
        if (string.IsNullOrWhiteSpace(rawContent))
        {
            throw new InvalidTabFormatException("Zawartość pliku z tabulaturą jest pusta.");
        }

        var lines = rawContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

        // Na potrzeby uproszczenia przyjmujemy domyślny tytuł i wykonawcę
        var song = new Song("Utwór tekstowy", "Nieznany wykonawca");
        var currentSection = new SongSection("Główna");
        song.AddSection(currentSection);

        foreach (var rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine)) continue;

            // Prosta heurystyka rozróżniania tabulatury od tekstu piosenki
            if (rawLine.Contains("-") && (rawLine.Contains("e|") || rawLine.Contains("B|") || rawLine.Contains("G|") || rawLine.Contains("D|") || rawLine.Contains("A|") || rawLine.Contains("E|")))
            {
                currentSection.AddLine(new SongLine(null, rawLine));
            }
            else
            {
                currentSection.AddLine(new SongLine(rawLine, null));
            }
        }

        return song;
    }
}