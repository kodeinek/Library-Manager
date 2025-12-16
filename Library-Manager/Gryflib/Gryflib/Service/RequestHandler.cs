
using Avalonia.Interactivity;
using System;
using System.Windows.Input;
	



namespace Gryflib.Service
{
	public interface INavigationHost
	{
		void GoToLanding();
		void GoToLogin();
		void GoToNewListing();
		void GoToListing(int Id);
		void GoToEditListing(Book book);

	}

	public class RequestHandler : QueryController
	{
		public RequestHandler()
		{

		}
	}
}
