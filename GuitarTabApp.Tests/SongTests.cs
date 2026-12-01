using Xunit;
using GuitarTabApp.Core;

namespace GuitarTabApp.Tests;

public class SongTests
{
    [Fact]
    public void Constructor_ValidArguments_CreatesSong()
    {
        // Act
        var song = new Song("Master of Puppets", "Metallica");

        // Assert
        Assert.Equal("Master of Puppets", song.Title);
        Assert.Equal("Metallica", song.Artist);
        Assert.Empty(song.Sections);
    }

    [Theory]
    [InlineData("", "Metallica")]
    [InlineData("   ", "Metallica")]
    [InlineData(null, "Metallica")]
    public void Constructor_InvalidTitle_ThrowsArgumentException(string? invalidTitle, string artist)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Song(invalidTitle!, artist));
    }

    [Fact]
    public void AddSection_ValidSection_AddsToSections()
    {
        // Arrange
        var song = new Song("Nothing Else Matters", "Metallica");
        var section = new SongSection("Intro");

        // Act
        song.AddSection(section);

        // Assert
        Assert.Single(song.Sections);
        Assert.Equal("Intro", song.Sections.First().Name);
    }

    [Fact]
    public void SongLine_ValidData_CreatesLine()
    {
        // Act
        var line = new SongLine("Hey hey, my my", "e|---0---|");

        // Assert
        Assert.Equal("Hey hey, my my", line.Lyrics);
        Assert.Equal("e|---0---|", line.Tablature);
    }

    [Fact]
    public void SongLine_BothNullOrWhitespace_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new SongLine("", "   "));
    }
}