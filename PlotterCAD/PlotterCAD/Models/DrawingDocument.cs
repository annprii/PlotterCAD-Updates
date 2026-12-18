using System.Collections.ObjectModel;

namespace PlotterCAD.Models;

public class DrawingDocument
{
    public string Name { get; set; } = "Unbenanntes Projekt";
    public double WidthMm { get; set; } = 200;
    public double HeightMm { get; set; } = 150;
    public string Unit { get; set; } = "mm";
    public ObservableCollection<DrawingLayer> Layers { get; set; } = new();
}
