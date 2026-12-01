using Xunit;
using GuitarTabApp.Core;

namespace GuitarTabApp.Tests;

public class PlainTextTabParserTests
{
    [Fact]
    public void Parse_ValidContent_ReturnsSongWithSectionsAndLines()
    {
        // Arrange
        var parser = new PlainTextTabParser();
        var content = "e|---0---\nB|---1---\nTekst zwrotki";

        // Act
        var song = parser.Parse(content);

        // Assert
        Assert.NotNull(song);
        Assert.Single(song.Sections);
        Assert.Equal(3, song.Sections.First().Lines.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Parse_EmptyOrWhitespaceContent_ThrowsInvalidTabFormatException(string? emptyContent)
    {
        // Arrange
        var parser = new PlainTextTabParser();

        // Act & Assert
        Assert.Throws<InvalidTabFormatException>(() => parser.Parse(emptyContent!));
    }
}