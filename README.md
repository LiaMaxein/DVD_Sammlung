# DVD-Sammlung WPF Anwendung

Eine moderne Windows Desktop Anwendung zur Verwaltung von DVDs implementiert mit WPF und MVVM-Architektur.

## Hauptfunktionen

### MVVM-Architektur
- **Models**: DVD und Schauspieler Klassen mit INotifyPropertyChanged
- **ViewModels**: MainViewModel mit ICommand Implementierung
- **Views**: MainWindow mit SplitView Master/Detail-Ansicht

### Layout Container (≥ 3)
- **DockPanel**: Für Menü, Statusleiste und Hauptinhalt
- **Grid**: Für Master/Detail Layout mit Spaltenteilung
- **StackPanel**: Für Buttons und Formularfelder

### Content Controls (≥ 3)
- **Label**: Für Beschriftungen
- **TextBox**: Für Texteingaben mit UpdateSourceTrigger
- **Image**: Für DVD-Cover Bilder

### Headered Controls (≥ 4)
- **Menu**: Hauptmenü mit Datei, Bearbeiten, Ansicht, Hilfe
- **GroupBox**: Für DVD-Sammlung und DVD-Details
- **MenuItem**: Untermenüpunkte
- **StatusBar**: Statusanzeige unten

### Items Controls (≥ 2)
- **ListBox**: Für die DVD-Liste
- **ItemsControl**: Für die Schauspieler-Liste

## Data Binding Features

### UpdateSourceTrigger
- **PropertyChanged**: Text in TextBoxen wird sofort übertragen
- **LostFocus**: Alternative für Validierungseingaben

### Attached Properties
- **WatermarkTextHelper.Watermark**: Für Platzhaltertext in TextBoxen

### Property-Element-Syntax
- **DataTemplates**: Für DVD-Liste und Schauspieler
- **Styles**: Für modernes Design
- **ControlTemplates**: Für angepasste Button- und TextBox-Designs

## Fachlogiken bei Property-Änderungen

### Bewertungssystem mit Smiley-Anzeige
- **≥ 5 Sterne**: 😊 "Ausgezeichnet!"
- **≥ 3 Sterne**: 😐 "Gut"  
- **≥ 1 Stern**: 😢 "Könnte besser sein"
- **Keine Bewertung**: 🤷

### Favoriten-System
- **IstFavorit**: ❤️ Favorit / 🤍 Nicht Favorit

### ObservableCollection
- Automatische UI-Updates bei Hinzufügen/Entfernen von DVDs
- Live-Suche mit sofortigen Ergebnissen

## CRUD-Funktionalitäten
- **Create**: Neue DVDs über Menü oder Button
- **Read**: Master/Detail-Ansicht mit vollständiger Liste
- **Update**: DVDs bearbeiten mit Speichern/Abbrechen
- **Delete**: DVDs löschen aus der Sammlung

## Beispiel-DVDs (vordefiniert)

### Herr der Ringe Trilogie
- Die Gefährten (2001)
- Die zwei Türme (2002) 
- Die Rückkehr des Königs (2003)

### Der Hobbit Trilogie
- Eine unerwartete Reise (2012)
- Smaugs Einöde (2013)
- Die Schlacht der Fünf Heere (2014)

### Weitere Filme
- The Avengers (2012)
- Seite an Seite (1998)
- Liebe auf Umwegen (2001)
- Crazy, Stupid, Love. (2011)
- Haben Sie das von den Morgans gehört? (2009)
- Babel (2006)
- Legenden der Leidenschaft (1994)
- Love Actually (2003)
- Bodyguard (1992)
- Harry Potter 1 (2001)

## Modernes Design
- Material Design inspirierte Farben
- Runde Ecken und abgestufte Schatten
- Hover-Effekte und Animationen
- Konsistente Typografie mit Segoe UI

## Suchfunktion
- Live-Suche über Titel, Genre, Produzenten und Schauspieler
- Sofortige Ergebnisse mit ObservableCollection

## Technologie Stack
- **.NET Framework 4.8**
- **WPF** mit XAML
- **C# 7.3**
- **MVVM Pattern**
- **ObservableCollection** für Datenbindung

## Build & Ausführung

```bash
# Projekt kompilieren
dotnet build

# Oder in Visual Studio: Projekt → Erstellen (Strg+Shift+B)
