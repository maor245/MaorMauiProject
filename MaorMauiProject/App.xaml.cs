using MaorMauiProject.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MaorMauiProject
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignInNew());
            return new Window(navPage);
        }
    }
}