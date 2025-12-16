using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gryflib.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;



namespace Gryflib.ViewModels;

public partial class NewListingModel : ViewModelBase
{
	private readonly INavigationHost? _nav;

	private readonly Book? EditedBook;

	[ObservableProperty] private string title;
	[ObservableProperty] private string author;
	[ObservableProperty] private string description;
	[ObservableProperty] private string heldBy;

	public ObservableCollection<Pair> CategoryList { get; set; }

	public bool IsEditMode => EditedBook != null;
	public NewListingModel(INavigationHost nav)
	{
		_nav = nav;
		InitializeNewBook();
	}

	public NewListingModel(INavigationHost nav, Book book)
	{
		_nav = nav;
		EditedBook = book;
		LoadBookData();
	}

	private void InitializeNewBook()
	{
		title = string.Empty;
		author = string.Empty;
		description = string.Empty;
		heldBy = string.Empty;
		LoadCategories(false);
	}

	private void LoadBookData()
	{
		if (EditedBook != null)
		{
			title = EditedBook.Title;
			author = EditedBook.Author;
			description = EditedBook.Description;
			heldBy = EditedBook.HeldBy.Name;
			LoadCategories(true, EditedBook);
		}
	}

	private void LoadCategories(bool isEdit = false, Book? book = null)
	{
		var categoryNames = isEdit
			? book.BookCategories.Select(bc => bc.Category.Name).ToHashSet()
			: new HashSet<string>();

		CategoryList = new ObservableCollection<Pair>
		{
			new("C", categoryNames.Contains("C")),
			new("C++", categoryNames.Contains("C++")),
			new("C#", categoryNames.Contains("C#")),
			new("Python", categoryNames.Contains("Python")),
			new("Java", categoryNames.Contains("Java")),
			new("API", categoryNames.Contains("API")),
			new("UI", categoryNames.Contains("UI")),
			new("Assembly", categoryNames.Contains("Assembly"))
		};
	}

	[RelayCommand]
	private void Cancel() => _nav?.GoToLanding();

	[RelayCommand]
	private async void Save()
	{
		var newBook = new Book
		{
			Title = Title,
			Author = Author,
			Description = Description,
			HeldById = RQ.GetHolderByName(HeldBy)?.Id ?? 1,

			BookCategories = CategoryList
				.Where(p => p.Selected)
				.Select(p => new BookCategory
				{
					CategoryId = GetCategoryId(p.Text),
					BookId = IsEditMode ? EditedBook.Id : 0
				})
				.ToList()
		};

		if (IsEditMode)
		{
			newBook.Id = EditedBook.Id;
			RQ.UpdateBook(newBook);
		}
		else
		{
			RQ.AddBook(newBook);
		}

		_nav?.GoToLanding();
	}

	private int GetCategoryId(string categoryName)
	{ 
		return categoryName switch
		{
			"C" => 1,
			"C++" => 2,
			"C#" => 3,
			"Python" => 4,
			"Java" => 5,
			"API" => 6,
			"UI" => 7,
			"Assembly" => 8,
			_ => 1
		};
	}
}

public partial class Pair : ObservableObject
{
	[ObservableProperty] private string text;
	[ObservableProperty] private bool selected;

	public Pair(string text, bool selected)
	{
		Text = text;
		Selected = selected;
	}
}