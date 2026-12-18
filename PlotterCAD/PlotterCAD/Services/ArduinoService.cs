namespace PlotterCAD.Services;

// Serielle Kommunikation wird erst nach Festlegung des Arduino-Modells und
// der Firmware-Befehlssprache implementiert.
public class ArduinoService
{
    public bool IsConnected { get; private set; }

    public Task ConnectAsync(string portName, int baudRate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Arduino-Verbindung ist für Phase 2 vorgesehen.");
    }
}
