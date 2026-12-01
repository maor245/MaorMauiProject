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
        public ICommand GoToSignUpCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            GoToSignUpCommand = new Command(GoToSignUp);

        }
        private async void GoToSignUp()
        {
            await _navigation.PushAsync(new SignUpView());

        }
    }
}
