using TerminalQr.Services;
using TerminalQr.Rendering;

if (args.Length == 0)
{
    Console.WriteLine("Usage: TerminalQr <text>");
    return;
}

var input = args[0];

var service = new QrService();
var renderer = new ConsoleRenderer();

var qrData = service.Generate(input);
renderer.Render(qrData);