using System.Text.Json;
using PlotterCAD.Models;

namespace PlotterCAD.Services;

public static class ProjectService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static void Save(DrawingDocument document, string path)
    {
        var json = JsonSerializer.Serialize(document, Options);
        File.WriteAllText(path, json);
    }

    public static DrawingDocument Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<DrawingDocument>(json)
               ?? throw new InvalidDataException("Die Projektdatei ist ungültig.");
    }
}
