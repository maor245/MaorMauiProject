
using CommunityToolkit.Mvvm.ComponentModel;
using MaorMauiProject.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MaorMauiProject.ViewModels
{
    public class SignInPageViewModel : ObservableObject
    {
        private INavigation _navigation;
        private string? _userName;
        public ICommand GoToSignUpCommand {  get; }
        public SignInPageViewModel(INavigation navigation)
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
