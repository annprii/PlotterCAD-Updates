# PlotterCAD

Windows-Desktop-CAD für einen Arduino-gesteuerten 2D-Zeichenplotter.

## Voraussetzungen
- Windows 11
- Visual Studio 2022 oder neuer
- .NET 10 SDK
- Workload „.NET-Desktopentwicklung“

## Start
1. `PlotterCAD.sln` in Visual Studio öffnen.
2. Wiederherstellen und kompilieren.
3. Projekt `PlotterCAD` als Startprojekt setzen.
4. Mit F5 starten.

## Aktueller Stand
- WPF-Grundfenster im CAD-Stil
- Projektmodell mit Ebenen
- Ebenen hinzufügen und löschen
- Stiftdefinition pro Ebene
- JSON-basierte Projektspeicherung
- Platzhalter für Import, Export und Arduino

## Geplante nächste Schritte
1. Echte CAD-Objekte und interaktive Zeichenfläche
2. Auswahl, Verschieben, Löschen, Undo/Redo
3. Stift- und Ebeneneigenschaften bearbeiten
4. SVG- und DXF-Import/Export
5. PNG/JPG-Vektorisierung
6. Plotter-Simulation und Arduino-Anbindung

## Architekturhinweis
Alle CAD-Koordinaten sollen in Millimetern gespeichert werden. Die Bildschirmdarstellung
übersetzt diese Werte anhand des Zoomfaktors in WPF-Pixel. So bleibt die Zeichnung
unabhängig von Bildschirmauflösung und Zoom maßhaltig.
