using System.Text.RegularExpressions;

namespace GuitarTabApp.Core;

public class ChordProParser : ITabParser
{
    public Song Parse(string rawContent)
    {
        if (string.IsNullOrWhiteSpace(rawContent))
        {
            throw new InvalidTabFormatException("Zawartość pliku ChordPro jest pusta.");
        }

        string title = "Utwór ChordPro";
        string artist = "Nieznany wykonawca";

        var lines = rawContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        var sections = new List<(string Name, List<SongLine> Lines)>();
        var currentSectionName = "Główna";
        var currentLines = new List<SongLine>();

        foreach (var rawLine in lines)
        {
            var trimmed = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                continue;
            }

            if (trimmed.StartsWith("{") && trimmed.EndsWith("}"))
            {
                var directiveContent = trimmed[1..^1].Trim();
                var colonIndex = directiveContent.IndexOf(':');
                var directiveName = colonIndex >= 0
                    ? directiveContent[..colonIndex].Trim().ToLowerInvariant()
                    : directiveContent.ToLowerInvariant();
                var directiveValue = colonIndex >= 0
                    ? directiveContent[(colonIndex + 1)..].Trim()
                    : string.Empty;

                switch (directiveName)
                {
                    case "t":
                    case "title":
                        if (!string.IsNullOrWhiteSpace(directiveValue))
                        {
                            title = directiveValue;
                        }
                        break;

                    case "a":
                    case "artist":
                        if (!string.IsNullOrWhiteSpace(directiveValue))
                        {
                            artist = directiveValue;
                        }
                        break;

                    case "sov":
                    case "start_of_verse":
                    case "soc":
                    case "start_of_chorus":
                    case "soh":
                    case "start_of_tab":
                        FlushSection(sections, currentSectionName, currentLines);
                        currentLines = new List<SongLine>();
                        currentSectionName = !string.IsNullOrWhiteSpace(directiveValue)
                            ? directiveValue
                            : FormatDefaultSectionName(directiveName);
                        break;

                    case "eov":
                    case "end_of_verse":
                    case "eoc":
                    case "end_of_chorus":
                    case "eoh":
                    case "end_of_tab":
                        FlushSection(sections, currentSectionName, currentLines);
                        currentLines = new List<SongLine>();
                        currentSectionName = "Główna";
                        break;
                }

                continue;
            }

            var songLine = ParseChordProLine(rawLine);
            if (songLine is not null)
            {
                currentLines.Add(songLine);
            }
        }

        FlushSection(sections, currentSectionName, currentLines);

        if (sections.Count == 0)
        {
            throw new InvalidTabFormatException("Plik ChordPro nie zawiera żadnych linii utworu.");
        }

        var song = new Song(title, artist);
        foreach (var (sectionName, sectionLines) in sections)
        {
            if (sectionLines.Count == 0)
            {
                continue;
            }

            var section = new SongSection(sectionName);
            foreach (var line in sectionLines)
            {
                section.AddLine(line);
            }
            song.AddSection(section);
        }

        if (song.Sections.Count == 0)
        {
            throw new InvalidTabFormatException("Plik ChordPro nie zawiera poprawnych sekcji z treścią.");
        }

        return song;
    }

    private static SongLine? ParseChordProLine(string line)
    {
        if (!line.Contains('[') && !line.Contains(']'))
        {
            return string.IsNullOrWhiteSpace(line) ? null : new SongLine(line.Trim(), null);
        }

        var chordPositions = new List<(int Column, string Chord)>();
        var lyricsBuilder = new System.Text.StringBuilder();
        int i = 0;

        while (i < line.Length)
        {
            if (line[i] == '[')
            {
                int closeIndex = line.IndexOf(']', i + 1);
                if (closeIndex == -1)
                {
                    throw new InvalidTabFormatException($"Niezamknięty nawias akordu w linii: \"{line}\".");
                }

                var chord = line[(i + 1)..closeIndex].Trim();
                if (string.IsNullOrWhiteSpace(chord))
                {
                    throw new InvalidTabFormatException($"Pusty akord w nawiasach kwadratowych w linii: \"{line}\".");
                }

                chordPositions.Add((lyricsBuilder.Length, chord));
                i = closeIndex + 1;
            }
            else if (line[i] == ']')
            {
                throw new InvalidTabFormatException($"Nieoczekiwany znak ']' w linii: \"{line}\".");
            }
            else
            {
                lyricsBuilder.Append(line[i]);
                i++;
            }
        }

        var lyrics = lyricsBuilder.ToString().Trim();
        var chordLine = BuildChordLine(chordPositions);

        return new SongLine(
            string.IsNullOrWhiteSpace(lyrics) ? null : lyrics,
            string.IsNullOrWhiteSpace(chordLine) ? null : chordLine);
    }

    private static string BuildChordLine(List<(int Column, string Chord)> chords)
    {
        if (chords.Count == 0)
        {
            return string.Empty;
        }

        var chars = new List<char>();
        foreach (var (col, chord) in chords)
        {
            while (chars.Count < col)
            {
                chars.Add(' ');
            }

            // Jeśli poprzedni akord zachodziłby na bieżącą kolumnę, dodaj odstęp
            if (chars.Count > col && chars[col] != ' ')
            {
                chars.Add(' ');
            }

            foreach (char c in chord)
            {
                chars.Add(c);
            }
        }

        return new string(chars.ToArray()).TrimEnd();
    }

    private static void FlushSection(
        List<(string Name, List<SongLine> Lines)> sections,
        string name,
        List<SongLine> lines)
    {
        if (lines.Count > 0)
        {
            sections.Add((name, lines));
        }
    }

    private static string FormatDefaultSectionName(string directiveName)
    {
        return directiveName switch
        {
            "sov" or "start_of_verse" => "Zwrotka",
            "soc" or "start_of_chorus" => "Refren",
            "soh" or "start_of_tab" => "Tabulatura",
            _ => "Sekcja"
        };
    }
}