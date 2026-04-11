using TerminalQr.Services;

namespace TerminalQr.Tests;

public class QrServiceTests
{
    private readonly QrService _sut = new();

    [Fact]
    public void Generate_ReturnsNonNullData()
    {
        var result = _sut.Generate("https://github.com");

        Assert.NotNull(result);
    }

    [Fact]
    public void Generate_ProducesSquareMatrix()
    {
        var result = _sut.Generate("https://github.com");
        var matrix = result.ModuleMatrix;

        Assert.Equal(matrix.Count, matrix[0].Count);
    }

    [Fact]
    public void Generate_MatrixHasPositiveSize()
    {
        var result = _sut.Generate("hello");

        Assert.True(result.ModuleMatrix.Count > 0);
    }

    [Fact]
    public void Generate_EmptyString_DoesNotThrow()
    {
        var exception = Record.Exception(() => _sut.Generate(string.Empty));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("https://example.com")]
    [InlineData("Hello, World! 123")]
    public void Generate_VariousInputs_ReturnNonNullData(string input)
    {
        var result = _sut.Generate(input);

        Assert.NotNull(result);
    }
}
