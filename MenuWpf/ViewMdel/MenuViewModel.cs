using Domain.Models;
using Framework;
using MenuWpf.Commands;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace MenuWpf.ViewModels
{
    public class MenuViewModel : BaseViewModel
    {
        private readonly MenuRepository _repo;

        public ObservableCollection<Menu> Menus { get; set; }
        public ObservableCollection<Menu> FilteredMenus { get; set; }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        private string _inputCode;
        public string InputCode
        {
            get => _inputCode;
            set { _inputCode = value; OnPropertyChanged(); }
        }

        private string _inputName;
        public string InputName
        {
            get => _inputName;
            set { _inputName = value; OnPropertyChanged(); }
        }

        private double _inputPrice;
        public double InputPrice
        {
            get => _inputPrice;
            set { _inputPrice = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        private Menu _selectedMenu;
        public Menu SelectedMenu
        {
            get => _selectedMenu;
            set
            {
                _selectedMenu = value;
                OnPropertyChanged();

                if (_selectedMenu != null)
                {
                    InputCode = _selectedMenu.Code;
                    InputName = _selectedMenu.Name;
                    InputPrice = (double)_selectedMenu.Price;
                }
            }
        }

        public MenuViewModel(MenuRepository repo)
        {
            _repo = repo;

            LoadData();

            AddCommand = new RelayCommand(Add);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
            SearchCommand = new RelayCommand(Search);
            RefreshCommand = new RelayCommand(Refresh);
        }

        private void LoadData()
        {
            var data = _repo.GetAll();
            Menus = new ObservableCollection<Menu>(data);
            FilteredMenus = new ObservableCollection<Menu>(Menus);

            OnPropertyChanged(nameof(Menus));
            OnPropertyChanged(nameof(FilteredMenus));
        }

        private void Add(object obj)
        {
            if (string.IsNullOrWhiteSpace(InputCode) ||
                string.IsNullOrWhiteSpace(InputName) ||
                InputPrice <= 0)
                return;

            var menu = new Menu
            {
                Code = InputCode,
                Name = InputName,
                Price = (decimal)InputPrice
            };

            _repo.Add(menu);
            Refresh(null);
        }

        private void Update(object obj)
        {
            if (SelectedMenu == null)
                return;

            if (string.IsNullOrWhiteSpace(InputCode) ||
                string.IsNullOrWhiteSpace(InputName) ||
                InputPrice <= 0)
                return;

            SelectedMenu.Code = InputCode;
            SelectedMenu.Name = InputName;
            SelectedMenu.Price = (decimal)InputPrice;

            _repo.Update(SelectedMenu);
            Refresh(null);
        }

        private void Delete(object obj)
        {
            if (SelectedMenu == null)
                return;

            _repo.Delete(SelectedMenu.Id);
            Refresh(null);
        }

        private void Search(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredMenus = new ObservableCollection<Menu>(Menus);
            }
            else
            {
                var result = Menus.Where(x =>
                    x.Code.ToLower().Contains(SearchText.ToLower()) ||
                    x.Name.ToLower().Contains(SearchText.ToLower()))
                    .ToList();

                FilteredMenus = new ObservableCollection<Menu>(result);
            }

            OnPropertyChanged(nameof(FilteredMenus));
        }

        private void Refresh(object obj)
        {
            LoadData();
            ClearInputs();
        }

        private void ClearInputs()
        {
            InputCode = "";
            InputName = "";
            InputPrice = 0;
            SelectedMenu = null;
        }
    }
}