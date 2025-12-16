using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Gryflib.ViewModels;


namespace Gryflib.Service
{
    public class BookListItem
    {
        public string Title { get; set; } = string.Empty;
        public Holder HeldBy { get; set; } = new Holder();
		public bool IsInLibrary => HeldBy.Name.ToLower() == "library";

		public int Id { get; set; }
		public BookListItem() {

		}
		public BookListItem(string title, string held)
		{
			Title = title;
			HeldBy = new Holder(held);
		}
	}


    public class QueryController
    {

        private readonly GryflibContext _context;
        public QueryController()
        {
            _context = new GryflibContext();
            _context.Database.EnsureCreated();
        }
        public List<BookListItem> GetAllBooks()
        {
            return _context.Books
                .Select(b => new BookListItem
                {
					Id = b.Id,
                    Title = b.Title,
                    HeldBy = b.HeldBy

				})
                .ToList();
        }

		public List<Book> GetFilteredBooks(string searchText)
		{
			return _context.Books
				.Include(b => b.HeldBy)
				.Include(b => b.BookCategories)
					.ThenInclude(bc => bc.Category)
				.Where(b => b.Title.Contains(searchText) || b.Author.Contains(searchText))
				.ToList();
		}


		public Book? GetBookById(int id)
		{
			return _context.Books
				.Include(b => b.HeldBy)
				.Include(b => b.BookCategories)
					.ThenInclude(bc => bc.Category)
				.FirstOrDefault(b => b.Id == id);
		}


		public Account? GetAccountByLogin(string login)
		{
			var holder = _context.Holders
				.FirstOrDefault(h => h.Login == login);

			if (holder == null)
				return null;

			return new Account(holder.Login, holder.Password, holder.Admin);
		}



		public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
		}
		public void UpdateBook(Book book)
		{
			var existingBook = _context.Books
				.Include(b => b.BookCategories)
				.FirstOrDefault(b => b.Id == book.Id);
			if (existingBook != null)
			{
				existingBook.Title = book.Title;
				existingBook.Description = book.Description;
				existingBook.Author = book.Author;
				existingBook.HeldById = book.HeldById;
				// Update categories
				existingBook.BookCategories.Clear();
				foreach (var bookCategory in book.BookCategories)
				{
					existingBook.BookCategories.Add(bookCategory);
				}
				_context.SaveChanges();
			}
		}

		public void DeleteBook(Book book)
		{
			var bookToDelete = _context.Books
				.Include(b => b.BookCategories)
				.FirstOrDefault(b => b.Id == book.Id);

			if (bookToDelete != null)
			{
				_context.Books.Remove(bookToDelete);
				_context.SaveChanges();
			}
		}

		public Holder? GetHolderByName(string name)
		{
			return _context.Holders.FirstOrDefault(h => h.Name.ToLower() == name.ToLower());
		}

		public Category? GetCategoryByName(string name)
		{
			return _context.Categories.FirstOrDefault(c => c.Name == name);
		}




	}



	public class GryflibContext : DbContext
	{
		public DbSet<Book> Books { get; set; } = null!;
		public DbSet<Holder> Holders { get; set; } = null!;
		public DbSet<Category> Categories { get; set; } = null!;
		public DbSet<BookCategory> BookCategories { get; set; } = null!;

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			var connectionString = "server=localhost;user=root;password=root;database=gryflibdb";
			options.UseMySQL(connectionString);
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<BookCategory>()
				.HasKey(bc => new { bc.BookId, bc.CategoryId });

			modelBuilder.Entity<BookCategory>()
				.HasOne(bc => bc.Book)
				.WithMany(b => b.BookCategories)
				.HasForeignKey(bc => bc.BookId);

			modelBuilder.Entity<BookCategory>()
				.HasOne(bc => bc.Category)
				.WithMany(c => c.BookCategories)
				.HasForeignKey(bc => bc.CategoryId);
		}
	}

	public class Book
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public int HeldById { get; set; }
		public Holder HeldBy { get; set; } = null!;
		public List<BookCategory> BookCategories { get; set; } = new();
	}

	public class Category
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public List<BookCategory> BookCategories { get; set; } = new();
	}

	public class BookCategory
	{
		public int BookId { get; set; }
		public Book Book { get; set; } = null!;
		public int CategoryId { get; set; }
		public Category Category { get; set; } = null!;
	}
	public class Holder
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Login { get; set; }

        public bool Admin { get; set; }


		public Holder()
		{
			Id = 0;
			Name = string.Empty;
			Surname = string.Empty;
			Email = string.Empty;
			Password = string.Empty;
            Login = string.Empty;
            Admin = false;
		}
		public Holder(string name)
		{
			Id = 0;
            Name = name;
			Surname = string.Empty;
			Email = string.Empty;
			Password = string.Empty;
            Login = string.Empty;
            Admin = false;
		}


	}

}

