using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using PlotterCAD.Commands;
using PlotterCAD.Models;
using PlotterCAD.Services;

namespace PlotterCAD.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private DrawingLayer? _selectedLayer;
    private string _statusText = "Projekt bereit";

    public DrawingDocument Document { get; private set; } = new();
    public DrawingLayer? SelectedLayer
    {
        get => _selectedLayer;
        set { _selectedLayer = value; OnPropertyChanged(); OnPropertyChanged(nameof(SelectedLayerName)); }
    }

    public string SelectedLayerName => SelectedLayer?.Name ?? "Keine Auswahl";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public ICommand AddLayerCommand { get; }
    public ICommand DeleteLayerCommand { get; }
    public ICommand NewProjectCommand { get; }
    public ICommand SaveProjectCommand { get; }

    public MainViewModel()
    {
        AddLayerCommand = new RelayCommand(AddLayer);
        DeleteLayerCommand = new RelayCommand(DeleteLayer, () => SelectedLayer != null);
        NewProjectCommand = new RelayCommand(NewProject);
        SaveProjectCommand = new RelayCommand(SaveProject);

        Document.Layers.Add(new DrawingLayer("Kontur", new PenDefinition
            { Name = "Stift 1 – Schwarz", ColorHex = "#222222", PlotterPenNumber = 1 }));
        Document.Layers.Add(new DrawingLayer("Details", new PenDefinition
            { Name = "Stift 2 – Blau", ColorHex = "#287CC4", PlotterPenNumber = 2 }));
        Document.Layers.Add(new DrawingLayer("Beschriftung", new PenDefinition
            { Name = "Stift 3 – Rot", ColorHex = "#D44B45", PlotterPenNumber = 3 }));

        SelectedLayer = Document.Layers.FirstOrDefault();
    }

    private void AddLayer()
    {
        int number = Document.Layers.Count + 1;
        var layer = new DrawingLayer($"Ebene {number}", new PenDefinition
        {
            Name = "Stift 1 – Schwarz",
            ColorHex = "#222222",
            PlotterPenNumber = 1
        });
        Document.Layers.Add(layer);
        SelectedLayer = layer;
        StatusText = $"{layer.Name} wurde erstellt";
    }

    private void DeleteLayer()
    {
        if (SelectedLayer == null || Document.Layers.Count <= 1)
        {
            MessageBox.Show("Mindestens eine Zeichenebene muss erhalten bleiben.",
                "PlotterCAD", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var old = SelectedLayer;
        Document.Layers.Remove(old);
        SelectedLayer = Document.Layers.FirstOrDefault();
        StatusText = $"{old.Name} wurde gelöscht";
    }

    private void NewProject()
    {
        Document = new DrawingDocument();
        Document.Layers.Add(new DrawingLayer("Ebene 1", new PenDefinition()));
        SelectedLayer = Document.Layers[0];
        OnPropertyChanged(nameof(Document));
        StatusText = "Neues Projekt erstellt";
    }

    private void SaveProject()
    {
        try
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PlotterCAD Projekt (*.pcad)|*.pcad|JSON (*.json)|*.json",
                FileName = "MeinProjekt.pcad"
            };
            if (dialog.ShowDialog() == true)
            {
                ProjectService.Save(Document, dialog.FileName);
                StatusText = "Projekt gespeichert";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Das Projekt konnte nicht gespeichert werden:\n{ex.Message}",
                "Speicherfehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
