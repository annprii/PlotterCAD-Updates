namespace PlotterCAD.Services;

// Importadapter für DXF, SVG, PNG und JPG werden in einer späteren Ausbaustufe ergänzt.
// Wichtig: Rasterbilder (PNG/JPG) müssen vor dem Plotten vektorisiert werden.
public class ImportService
{
    public string[] SupportedExtensions { get; } = [".dxf", ".svg", ".png", ".jpg", ".jpeg"];
}
