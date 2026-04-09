using QRCoder;

namespace TerminalQr.Rendering;

public class ConsoleRenderer
{
    public void Render(QRCodeData data)
    {
        var matrix = data.ModuleMatrix;

        foreach (var row in matrix)
        {
            foreach (var module in row)
            {
                bool isDark = module is bool b && b;

                Console.Write(isDark ? "██" : "  ");
            }
            Console.WriteLine();
        }
    }
}