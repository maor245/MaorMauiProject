using MaorMauiProject.Helpers;
using MaorMauiProject.Models;
using MaorMauiProject.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MaorMauiProject
{
    public partial class App : Application
    {
        public AppUser? CurrentUser { get; set; } = null;
        public bool Debug { get; set; } = true; // Set to false for production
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