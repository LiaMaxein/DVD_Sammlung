using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using DVD_Sammlung.Models;
using DVD_Sammlung.Repositories;
using DVD_Sammlung.Commands;

namespace DVD_Sammlung.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDVDRepository _repository;
        private ObservableCollection<DVD> _dvds;
        private DVD _selectedDVD;
        private string _searchText;
        private bool _isEditing;

        public ObservableCollection<DVD> DVDs
        {
            get => _dvds;
            set
            {
                _dvds = value;
                OnPropertyChanged(nameof(DVDs));
            }
        }

        public DVD SelectedDVD
        {
            get => _selectedDVD;
            set
            {
                _selectedDVD = value;
                OnPropertyChanged(nameof(SelectedDVD));
                OnPropertyChanged(nameof(HasSelection));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                Search();
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged(nameof(IsEditing));
            }
        }

        public bool HasSelection => SelectedDVD != null;

        // Commands
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand NewDVDCommand { get; }

        public MainViewModel()
        {
            _repository = new DVDRepository();
            DVDs = _repository.GetAll();

            AddCommand = new RelayCommand(AddDVD, () => true);
            EditCommand = new RelayCommand(EditDVD, () => HasSelection);
            DeleteCommand = new RelayCommand(DeleteDVD, () => HasSelection);
            SaveCommand = new RelayCommand(SaveDVD, () => true);
            CancelCommand = new RelayCommand(CancelEdit, () => true);
            NewDVDCommand = new RelayCommand(CreateNewDVD, () => true);
        }

        private void AddDVD()
        {
            CreateNewDVD();
        }

        private void CreateNewDVD()
        {
            var newDVD = new DVD
            {
                Titel = "Neuer Film",
                Erscheinungsjahr = DateTime.Now.Year,
                Genre = "Unbekannt",
                Produzenten = "Unbekannt",
                Bewertung = 3,
                BildPfad = "/Images/default.jpg"
            };

            SelectedDVD = newDVD;
            IsEditing = true;
        }

        private void EditDVD()
        {
            if (SelectedDVD != null)
            {
                IsEditing = true;
            }
        }

        private void DeleteDVD()
        {
            if (SelectedDVD != null)
            {
                _repository.Delete(SelectedDVD.Id);
                DVDs = _repository.GetAll();
                SelectedDVD = null;
                IsEditing = false;
            }
        }

        private void SaveDVD()
        {
            if (SelectedDVD != null)
            {
                if (SelectedDVD.Id == 0)
                {
                    _repository.Add(SelectedDVD);
                }
                else
                {
                    _repository.Update(SelectedDVD);
                }
                DVDs = _repository.GetAll();
                IsEditing = false;
            }
        }

        private void CancelEdit()
        {
            SelectedDVD = null;
            IsEditing = false;
        }

        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                DVDs = _repository.GetAll();
            }
            else
            {
                DVDs = _repository.Search(SearchText);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}