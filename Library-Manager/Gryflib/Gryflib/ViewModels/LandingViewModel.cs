using Avalonia.Controls;

using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;

using System.Collections.ObjectModel;
using System.Windows.Input;






namespace Gryflib.ViewModels
{
	public partial class LandingViewModel : ViewModelBase
	{
		private readonly INavigationHost? _nav;

		public ObservableCollection<BookListItem> BookList { get; private set; }

		public LandingViewModel(INavigationHost nav)
		{
			_nav = nav;
			BookList = new ObservableCollection<BookListItem>(RQ.GetAllBooks());

		}
		public LandingViewModel()
		{
			BookList = new ObservableCollection<BookListItem>(RQ.GetAllBooks());
		}


		[RelayCommand]
		private void GoToNewListing() => _nav?.GoToNewListing();

		[RelayCommand]
		private void GoToLogin() => _nav?.GoToLogin();

		[RelayCommand]
		private void GoToListing(int Id) => _nav?.GoToListing(Id);
	}
}
