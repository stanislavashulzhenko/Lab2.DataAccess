using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab4.WpfLibraries.ViewModels
{
    public class LibraryListViewModel : BaseViewModel
    {
        private readonly ILibraryRepository _repository;
        private readonly IPublisherRepository _publisherRepository;

        public LibraryListViewModel(ILibraryRepository repository, IPublisherRepository publisherRepository)
        {
            _repository = repository;
            _publisherRepository = publisherRepository;
            LoadLibrariesCommand = new RelayCommand(LoadLibraries);
            SelectLibraryCommand = new RelayCommand(LoadBooks);
            SearchCommand = new RelayCommand(SearchLibraries);
            ClearCommand = new RelayCommand(ClearSearch);
            SaveCommand = new RelayCommand(SaveLibrary, CanSaveLibrary);
            CancelCommand = new RelayCommand(CancelEdit);

            LoadPublishers();
        }

        public ICommand LoadLibrariesCommand { get; }
        public ICommand SelectLibraryCommand { get; }

        // 10.2

        public ObservableCollection<Library> Libraries { get; } = new();

        public ObservableCollection<Book> Books { get; } = new();


        // 10.3

        private Library? _selectedLibrary;

        public Library? SelectedLibrary
        {
            get => _selectedLibrary;
            set
            {
                if (SetProperty(ref _selectedLibrary, value))
                {
                    EditName = value?.Name;
                    EditAddress = value?.Address;
                    EditWebsite = value?.Website;
                    ErrorMessage = null;
                    SaveCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private bool _isCollectionEmpty;

        public bool IsCollectionEmpty
        {
            get => _isCollectionEmpty;
            set => SetProperty(ref _isCollectionEmpty, value);
        }


        // 10.4

        public void LoadLibraries()
        {
            Libraries.Clear();
            foreach (var library in _repository.GetAll())
            {
                Libraries.Add(library);
            }

            IsCollectionEmpty = Libraries.Count == 0;
        }

        private void LoadBooks()
        {
            Books.Clear();
            if (SelectedLibrary == null)
            {
                return;
            }

            foreach (var book in _repository.GetBooksByLibraryId(SelectedLibrary.Id))
            {
                Books.Add(book);
            }
        }




        // indiv 
        public IRelayCommand SearchCommand { get; }
        public IRelayCommand ClearCommand { get; }
        public IRelayCommand SaveCommand { get; }
        public IRelayCommand CancelCommand { get; }



        private string? _searchName;

        public string? SearchName
        {
            get => _searchName;
            set => SetProperty(ref _searchName, value);
        }


        private string? _searchAddress;

        public string? SearchAddress
        {
            get => _searchAddress;
            set => SetProperty(ref _searchAddress, value);
        }


        private string? _searchWebsite;

        public string? SearchWebsite
        {
            get => _searchWebsite;
            set => SetProperty(ref _searchWebsite, value);
        }


        public ObservableCollection<Publisher> Publishers { get; } = new();

        private Publisher? _selectedPublisher;
        public Publisher? SelectedPublisher
        {
            get => _selectedPublisher;
            set => SetProperty(ref _selectedPublisher, value);
        }


        private bool _onlyThickBooks;
        public bool OnlyThickBooks
        {
            get => _onlyThickBooks;
            set => SetProperty(ref _onlyThickBooks, value);
        }


        private void SearchLibraries()
        {
            var criteria = new LibrarySearchCriteria
            {
                Name = SearchName,
                Address = SearchAddress,
                Website = SearchWebsite,
                Publisher = SelectedPublisher,
                OnlyThickBooks = OnlyThickBooks
            };

            var result = _repository.Search(criteria);

            Libraries.Clear();
            foreach (var library in result)
            {
                Libraries.Add(library);
            }

            IsCollectionEmpty = Libraries.Count == 0;
        }


        private void ClearSearch()
        {
            SearchName = null;
            SearchAddress = null;
            SearchWebsite = null;
            SelectedPublisher = null;
            OnlyThickBooks = false;

            SearchLibraries();
        }


        private void LoadPublishers()
        {
            Publishers.Clear();
            foreach (var publisher in _publisherRepository.GetAll())
            {
                Publishers.Add(publisher);
            }
        }


        private string? _editName;
        public string? EditName
        {
            get => _editName;
            set
            {
                if (SetProperty(ref _editName, value))
                {
                    SaveCommand.NotifyCanExecuteChanged();
                }
            }
        }


        private string? _editAddress;
        public string? EditAddress
        {
            get => _editAddress;
            set
            {
                if (SetProperty(ref _editAddress, value))
                {
                    SaveCommand.NotifyCanExecuteChanged();
                }
            }
        }


        private string? _editWebsite;
        public string? EditWebsite
        {
            get => _editWebsite;
            set
            {
                if (SetProperty(ref _editWebsite, value))
                {
                    SaveCommand.NotifyCanExecuteChanged();
                }
            }
        }


        private bool CanSaveLibrary()
        {
            return SelectedLibrary != null
                && !string.IsNullOrWhiteSpace(EditName)
                && !string.IsNullOrWhiteSpace(EditAddress)
                && !string.IsNullOrWhiteSpace(EditWebsite);
        }


        private void SaveLibrary()
        {
            if (SelectedLibrary == null)
            {
                return;
            }

            var library = new Library
            {
                Id = SelectedLibrary.Id,
                Name = EditName!.Trim(),
                Address = EditAddress!.Trim(),
                Website = EditWebsite!.Trim()
            };
            
            var results = new List<ValidationResult>();
            var context = new ValidationContext(library);
            if (!Validator.TryValidateObject(library, context, results, true))
            {
                ErrorMessage = string.Join(" ", results.Select(r => r.ErrorMessage));
                return;
            }

            try
            {
                _repository.Update(library);
                ErrorMessage = null;
                LoadLibraries();
            }
            catch (DbUpdateException)
            {
                ErrorMessage = "Neizdevās saglabāt izmaiņas datu bāzē.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Kļūda: " + ex.Message;
            }
        }


        private void CancelEdit()
        {
            EditName = null;
            EditAddress = null;
            EditWebsite = null;
            SelectedLibrary = null;
            ErrorMessage = null;
        }


        private string? _errorMessage;
        public string? ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

    }
}