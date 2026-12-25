using MaorMauiProject.ViewModels;
using MaorMauiProject.Views;

namespace MaorMauiProject
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            BindingContext = new AppShellViewModel();
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(AccountPage), typeof(AccountPage));
            

        }
    }
}
