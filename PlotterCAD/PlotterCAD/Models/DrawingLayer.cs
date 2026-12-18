using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PlotterCAD.Models;

public class DrawingLayer : INotifyPropertyChanged
{
    private string _name;
    private bool _isVisible = true;
    private bool _isLocked;

    public DrawingLayer(string name, PenDefinition pen)
    {
        _name = name;
        Pen = pen;
    }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public bool IsVisible
    {
        get => _isVisible;
        set { _isVisible = value; OnPropertyChanged(); }
    }

    public bool IsLocked
    {
        get => _isLocked;
        set { _isLocked = value; OnPropertyChanged(); }
    }

    public PenDefinition Pen { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
