namespace GuitarTabApp.Core;

public class Song
{
    private readonly List<SongSection> _sections = new();

    public string Title { get; private set; }
    public string Artist { get; private set; }
    public IReadOnlyCollection<SongSection> Sections => _sections.AsReadOnly();

    public Song(string title, string artist)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tytuł utworu nie może być pusty.", nameof(title));
        if (string.IsNullOrWhiteSpace(artist))
            throw new ArgumentException("Wykonawca nie może być pusty.", nameof(artist));

        Title = title;
        Artist = artist;
    }

    public void AddSection(SongSection section)
    {
        _sections.Add(section ?? throw new ArgumentNullException(nameof(section)));
    }
}