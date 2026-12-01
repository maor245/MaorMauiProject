using MaorMauiProject.ViewModels;

namespace MaorMauiProject.Views;

public partial class SignInPage : ContentPage
{
	public SignInPage()
	{
		InitializeComponent();
		BindingContext = new SignInPageViewModel(this.Navigation);
	}
}