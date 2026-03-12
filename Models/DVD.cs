using System.Collections.ObjectModel;
using System.ComponentModel;

namespace DVD_Sammlung.Models
{
    public class DVD : INotifyPropertyChanged
    {
        private int _bewertung;
        private bool _istFavorit;

        public int Id { get; set; }
        public string Titel { get; set; } = string.Empty;
        public int Erscheinungsjahr { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Produzenten { get; set; } = string.Empty;
        public string BildPfad { get; set; } = string.Empty;
        
        public ObservableCollection<Schauspieler> Schauspieler { get; set; } = new ObservableCollection<Schauspieler>();

        public int Bewertung
        {
            get => _bewertung;
            set
            {
                if (_bewertung != value)
                {
                    _bewertung = value;
                    OnPropertyChanged(nameof(Bewertung));
                    OnPropertyChanged(nameof(SmileyStatus));
                    OnPropertyChanged(nameof(SmileyText));
                }
            }
        }

        public bool IstFavorit
        {
            get => _istFavorit;
            set
            {
                if (_istFavorit != value)
                {
                    _istFavorit = value;
                    OnPropertyChanged(nameof(IstFavorit));
                    OnPropertyChanged(nameof(FavoritText));
                }
            }
        }

        public string SmileyStatus
        {
            get
            {
                if (Bewertung >= 5) return "🎉";
                if (Bewertung >=4) return "😊";
                if (Bewertung >= 3) return "😐";
                if (Bewertung >= 1) return "😢";
                return "🤷";
            }
        }

        public string SmileyText
        {
            get
            {
                if (Bewertung >= 5) return "Ausgezeichnet!";
                if (Bewertung >= 4) return "Schon gut";
                if (Bewertung >= 3) return "Okay";
                if (Bewertung >= 1) return "Könnte besser sein";
                return "Keine Bewertung";
            }
        }

        public string FavoritText => IstFavorit ? "❤️ Favorit" : "🤍 Nicht favorit";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{Titel} ({Erscheinungsjahr})";
        }
    }
}