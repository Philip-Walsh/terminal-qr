using QRCoder;

namespace TerminalQr.Services;

public class QrService
{
    public QRCodeData Generate(string input)
    {
        var generator = new QRCodeGenerator();
        return generator.CreateQrCode(input, QRCodeGenerator.ECCLevel.Q);
    }
}