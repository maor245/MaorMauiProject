using Android.Database;
using CommunityToolkit.Mvvm.ComponentModel;
using MaorMauiProject.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MaorMauiProject.ViewModels
{
    public class AppShellViewModel : ObservableObject
    {
        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }
        public ICommand LogoutCommand { get; }
        public AppShellViewModel()
        {
            LogoutCommand = new Command(Logout);
        }
        private async void Logout(object obj)
        {
            (App.Current as App)!.CurrentUser = null;
            OnPropertyChanged(nameof(IsAdmin));
            Application.Current.Windows[0].Page = new SignInPage();
        }
    }
}
