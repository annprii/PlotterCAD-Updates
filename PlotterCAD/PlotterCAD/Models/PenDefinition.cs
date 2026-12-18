using System.Windows.Media;
using System.Text.Json.Serialization;

namespace PlotterCAD.Models;

public class PenDefinition
{
    public string Name { get; set; } = "Schwarz";
    public string ColorHex { get; set; } = "#222222";
    public int PlotterPenNumber { get; set; } = 1;

    [JsonIgnore]
    public Brush ColorBrush
    {
        get
        {
            try { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(ColorHex)); }
            catch { return Brushes.Black; }
        }
    }
}
