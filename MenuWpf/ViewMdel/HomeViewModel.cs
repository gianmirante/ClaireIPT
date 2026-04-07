using MenuWpf.Commands;
using MenuWpf.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace MenuWpf.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand EnterMenuCommand { get; }

        public HomeViewModel()
        {
            EnterMenuCommand = new RelayCommand(o =>
            {
                var menu = App.Current
                    .GetType()
                    .GetProperty("Services")
                    .GetValue(App.Current) as IServiceProvider;

                var menuView = menu.GetService(typeof(MenuWpf.Views.MenuView))
                    as MenuWpf.Views.MenuView;

                var menuVM = menu.GetService(typeof(MenuViewModel))
                    as MenuViewModel;

                menuView.DataContext = menuVM;
                menuView.Show();

                foreach (Window window in Application.Current.Windows)
                {
                    if (window is Views.HomeView)
                        window.Close();
                }
            });
        }
    }
}