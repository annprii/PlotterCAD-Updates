namespace PlotterCAD.Models;

// Basistyp für spätere CAD-Objekte wie Linie, Kreis, Bogen, Text und Bild.
public abstract class DrawingObject
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string LayerName { get; set; } = "Ebene 1";
}
