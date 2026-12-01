namespace GuitarTabApp.Core;

public class SongSection
{
    private readonly List<SongLine> _lines = new();

    public string Name { get; private set; }
    public IReadOnlyCollection<SongLine> Lines => _lines.AsReadOnly();

    public SongSection(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Nazwa sekcji nie może być pusta.", nameof(name));
        }
        Name = name;
    }

    public void AddLine(SongLine line)
    {
        _lines.Add(line ?? throw new ArgumentNullException(nameof(line)));
    }
}