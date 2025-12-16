using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;



namespace Gryflib.ViewModels
{
	public partial class LoginViewModel : ViewModelBase
	{
		private readonly INavigationHost? nav;

		public LoginViewModel(INavigationHost nav) => this.nav = nav;
		public LoginViewModel() { }

		[ObservableProperty] private string login = string.Empty;
		[ObservableProperty] private string password = string.Empty;
		[ObservableProperty] private string loginFail = string.Empty;

		private Account? account;
		public Account? Account
		{
			get => account;
			set => SetProperty(ref account, value);
		}


		[RelayCommand]
		private void Login_()
		{
			var acc = RQ.GetAccountByLogin(Login);
			if (acc != null && acc.Password == Password)
			{
				CurrentAccount = acc;
				if (nav is MainViewModel mainView)
					mainView.RefreshLoginState();
				
				nav?.GoToLanding();
			}
			else
			{
				Account = null;
				LoginFail = "Invalid login or password.";
				Password = string.Empty;
			}
		}

		[RelayCommand]
		private void Cancel_() => nav?.GoToLanding();
	}


	public class Account : ObservableObject
	{
		private string login;
		public string Login
		{
			get => login;
			set => SetProperty(ref login, value);
		}

		private string password;
		public string Password
		{
			get => password;
			set => SetProperty(ref password, value);
		}

		private bool isAdmin;
		public bool Admin
		{
			get => isAdmin;
			set => SetProperty(ref isAdmin, value);
		}

		public Account(string login, string password, bool isAdmin = false)
		{
			this.login = login;
			this.password = password;
			Admin = isAdmin;
		}
	}

}

