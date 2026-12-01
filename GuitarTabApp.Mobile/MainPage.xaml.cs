using GuitarTabApp.Core;

namespace GuitarTabApp.Mobile;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnLoadSampleClicked(object sender, EventArgs e)
    {
        // Przykładowy tekst tabulatury do demonstracji
        var sampleContent = @"e|-----------------------------------|
B|-----------------------------------|
G|-----------------------------------|
D|------2-------2-------5-------5----|
A|----2---2---2---2---5---5---5---5--|
E|--0-------0-------3-------3--------|

Zwrotka 1
Stairway to heaven riff...
Here is some lyric line.";

        try
        {
            var parser = new PlainTextTabParser();
            var song = parser.Parse(sampleContent);

            var display = string.Empty;
            foreach (var section in song.Sections)
            {
                foreach (var line in section.Lines)
                {
                    display += (line.Tablature ?? line.Lyrics) + "\n";
                }
            }

            TabEditor.Text = display;
        }
        catch (Exception ex)
        {
            TabEditor.Text = $"Błąd wczytywania: {ex.Message}";
        }
    }
}