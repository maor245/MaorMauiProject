using CommunityToolkit.Mvvm.ComponentModel;
using MaorMauiProject.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using System.Xml.Schema;

namespace MaorMauiProject.ViewModels
{
    public partial class SignUpViewModel : ObservableObject //ViewModelBase
    {
        [ObservableProperty]
        private string? _firstName;
        private INavigation _navigation;
        public ICommand GoToSignInCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            GoToSignInCommand = new Command(GoToSignIn);

        }
        private async void GoToSignIn()
        {
            await _navigation.PushAsync(new SignInNew());

        }
    }
}
