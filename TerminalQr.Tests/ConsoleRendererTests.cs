using System.Text;
using TerminalQr.Rendering;
using TerminalQr.Services;

namespace TerminalQr.Tests;

public class ConsoleRendererTests
{
    private readonly QrService _service = new();
    private readonly ConsoleRenderer _sut = new();

    [Fact]
    public void Render_WritesOutputToConsole()
    {
        var originalOut = Console.Out;
        var buffer = new StringBuilder();

        try
        {
            Console.SetOut(new StringWriter(buffer));
            var data = _service.Generate("test");

            _sut.Render(data);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        Assert.False(string.IsNullOrWhiteSpace(buffer.ToString()));
    }

    [Fact]
    public void Render_OutputContainsBlockCharacters()
    {
        var originalOut = Console.Out;
        var buffer = new StringBuilder();

        try
        {
            Console.SetOut(new StringWriter(buffer));
            var data = _service.Generate("test");

            _sut.Render(data);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        Assert.Contains("██", buffer.ToString());
    }

    [Fact]
    public void Render_OutputHasMultipleLines()
    {
        var originalOut = Console.Out;
        var buffer = new StringBuilder();

        try
        {
            Console.SetOut(new StringWriter(buffer));
            var data = _service.Generate("multi-line test");

            _sut.Render(data);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        var lines = buffer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.True(lines.Length > 1);
    }
}
