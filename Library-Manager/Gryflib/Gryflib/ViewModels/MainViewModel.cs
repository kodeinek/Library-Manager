using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;

namespace Gryflib.ViewModels;

public partial class MainViewModel : ViewModelBase, INavigationHost
{
	[ObservableProperty]
	private ViewModelBase currentPage;

	public MainViewModel()
	{
		RefreshLoginState();
		CurrentPage = new LandingViewModel(this);
	}
	[RelayCommand]
	public void GoToLanding() => CurrentPage = new LandingViewModel(this);
	[RelayCommand]
	public void GoToLogin() {

		if (LoginState.Selected)
		{
			CurrentAccount = new("guest", "guest", false);
			RefreshLoginState();
			GoToLanding();
			return;
		}
		CurrentPage = new LoginViewModel(this); 
	
	
	}


	[RelayCommand]
	public void GoToNewListing() => CurrentPage = new NewListingModel(this);

	[RelayCommand]
	public void GoToListing(int id) => CurrentPage = new ListingDetailsViewModel(this, id);

	[RelayCommand]
	public void GoToEditListing(Book book) => CurrentPage = new NewListingModel(this, book);


}