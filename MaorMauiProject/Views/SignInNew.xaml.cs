using MaorMauiProject.ViewModels;

namespace MaorMauiProject.Views;

public partial class SignInNew : ContentPage
{
	public SignInNew()
	{
		InitializeComponent();
		BindingContext = new SignInPageViewModel(this.Navigation);
		
	}
}