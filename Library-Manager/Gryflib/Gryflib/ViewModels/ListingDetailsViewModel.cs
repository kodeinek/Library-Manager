using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gryflib.ViewModels
{
	public partial class ListingDetailsViewModel : ViewModelBase
	{
		private readonly INavigationHost _nav;

		public int Id { get; }


		public Book Book { get; set; }

		public ListingDetailsViewModel(INavigationHost nav, int id)
		{
			_nav = nav;
			Id = id;

			
			Book book = RQ.GetBookById(id);

			if (book != null)
			{
				Book = book;
			}
			else
			{
				// Handle the case where the book is not found
				Book = new Book
				{
					Title = "Book Not Found",
					Author = "Unknown",
					Description = "The requested book could not be found in the database.",
					HeldBy = new Holder("N/A")
				};
			}

		}


		[RelayCommand]
		public void Close() => _nav.GoToLanding();
		[RelayCommand]
		public void Borrow()
		{
			var holder = RQ.GetHolderByName(CurrentAccount.Login);
			if (holder is null)
				return;

			Book.HeldById = holder.Id;
			Book.HeldBy = holder;

			RQ.UpdateBook(Book);
			_nav.GoToLanding();
		}


		[RelayCommand]
		public void Return()
		{
			var library = RQ.GetHolderByName("Library");
			if (library is null)
				return;

			Book.HeldById = library.Id;
			Book.HeldBy = library;

			RQ.UpdateBook(Book);
			_nav.GoToLanding();
		}


		[RelayCommand]
		public void Edit()
		{
			_nav.GoToEditListing(Book);

		}	

	}
}
