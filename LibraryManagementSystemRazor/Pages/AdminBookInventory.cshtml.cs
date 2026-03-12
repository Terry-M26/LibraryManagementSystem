using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class AdminBookInventoryModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminBookInventoryModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string BookId { get; set; } = "";
        [BindProperty] public string BookName { get; set; } = "";
        [BindProperty] public string Language { get; set; } = "";
        [BindProperty] public string AuthorName { get; set; } = "";
        [BindProperty] public string PublisherName { get; set; } = "";
        [BindProperty] public string Edition { get; set; } = "";
        [BindProperty] public string BookCost { get; set; } = "";
        [BindProperty] public string NoOfPages { get; set; } = "";
        [BindProperty] public string BookDescription { get; set; } = "";
        [BindProperty] public string PublishDate { get; set; } = "";
        [BindProperty] public string ActualStock { get; set; } = "";
        [BindProperty] public string CurrentStock { get; set; } = "";
        [BindProperty] public string IssuedBooks { get; set; } = "";
        [BindProperty] public List<string> SelectedGenres { get; set; } = new();

        public List<BookItem> Books { get; set; } = new();
        public List<string> Authors { get; set; } = new();
        public List<string> Publishers { get; set; } = new();

        public List<string> Languages { get; } = new()
        {
            "English", "French", "German", "Spanish", "Japanese",
            "Chinese", "Arabic", "Portuguese", "Russian", "Korean"
        };

        public List<string> GenreOptions { get; } = new()
        {
            "Action", "Adventure", "Comedy", "Drama", "Fantasy",
            "Horror", "Mystery", "Romance", "Sci-Fi", "Slice of Life",
            "Thriller", "Non-Fiction", "Biography", "History", "Science"
        };

        public void OnGet()
        {
            Books = LoadBooks();
            PopulateDropdowns();
        }

        public IActionResult OnPostSearch()
        {
            Books = LoadBooks();
            PopulateDropdowns();
            var book = GetBookById(BookId);
            if (book != null)
            {
                BookName = book.BookName;
                Language = book.Language;
                AuthorName = book.AuthorName;
                PublisherName = book.PublisherName;
                Edition = book.Edition;
                BookCost = book.BookCost;
                NoOfPages = book.NoOfPages;
                BookDescription = book.BookDescription;
                PublishDate = book.PublishDate;
                ActualStock = book.ActualStock;
                CurrentStock = book.CurrentStock;
                IssuedBooks = book.IssuedBooks;
                SelectedGenres = book.Genre.Split(',').Select(g => g.Trim()).ToList();
            }
            else
            {
                TempData["Alert"] = "Invalid Book ID.";
            }
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (BookExists(BookId))
            {
                TempData["Alert"] = "Book with this ID already exists.";
                return RedirectToPage();
            }
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                const string sql = "INSERT INTO book_master_tbl (book_id, book_name, genre, author_name, publisher_name, language, edition, book_cost, no_of_pages, book_description) " +
                                   "VALUES (@book_id, @book_name, @genre, @author_name, @publisher_name, @language, @edition, @book_cost, @no_of_pages, @book_description)";
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@book_id", BookId);
                cmd.Parameters.AddWithValue("@book_name", BookName);
                cmd.Parameters.AddWithValue("@genre", string.Join(",", SelectedGenres));
                cmd.Parameters.AddWithValue("@author_name", AuthorName);
                cmd.Parameters.AddWithValue("@publisher_name", PublisherName);
                cmd.Parameters.AddWithValue("@language", Language);
                cmd.Parameters.AddWithValue("@edition", Edition);
                cmd.Parameters.AddWithValue("@book_cost", BookCost);
                cmd.Parameters.AddWithValue("@no_of_pages", NoOfPages);
                cmd.Parameters.AddWithValue("@book_description", BookDescription);
                con.Open(); cmd.ExecuteNonQuery();
                TempData["Alert"] = "Book added successfully.";
            }
            catch { TempData["Alert"] = "An unexpected error occurred."; }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate()
        {
            if (!BookExists(BookId))
            {
                TempData["Alert"] = "Book with this ID does not exist.";
                return RedirectToPage();
            }
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                const string sql = "UPDATE book_master_tbl SET book_name=@book_name, language=@language, publisher_name=@publisher_name, " +
                                   "author_name=@author_name, publish_date=@publish_date, genre=@genre, edition=@edition, book_cost=@book_cost, " +
                                   "no_of_pages=@no_of_pages, actual_stock=@actual_stock, current_stock=@current_stock, " +
                                   "issued_books=@issued_books, book_description=@book_description WHERE book_id=@book_id";
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@book_id", BookId);
                cmd.Parameters.AddWithValue("@book_name", BookName);
                cmd.Parameters.AddWithValue("@language", Language);
                cmd.Parameters.AddWithValue("@publisher_name", PublisherName);
                cmd.Parameters.AddWithValue("@author_name", AuthorName);
                cmd.Parameters.AddWithValue("@publish_date", string.IsNullOrWhiteSpace(PublishDate) ? DBNull.Value : (object)PublishDate);
                cmd.Parameters.AddWithValue("@genre", string.Join(",", SelectedGenres));
                cmd.Parameters.AddWithValue("@edition", Edition);
                cmd.Parameters.AddWithValue("@book_cost", BookCost);
                cmd.Parameters.AddWithValue("@no_of_pages", NoOfPages);
                cmd.Parameters.AddWithValue("@actual_stock", ActualStock);
                cmd.Parameters.AddWithValue("@current_stock", CurrentStock);
                cmd.Parameters.AddWithValue("@issued_books", IssuedBooks);
                cmd.Parameters.AddWithValue("@book_description", BookDescription);
                con.Open(); cmd.ExecuteNonQuery();
                TempData["Alert"] = "Book updated successfully.";
            }
            catch { TempData["Alert"] = "An unexpected error occurred."; }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete()
        {
            if (!BookExists(BookId))
            {
                TempData["Alert"] = "Book with this ID does not exist.";
                return RedirectToPage();
            }
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("DELETE FROM book_master_tbl WHERE book_id=@book_id", con);
                cmd.Parameters.AddWithValue("@book_id", BookId);
                con.Open(); cmd.ExecuteNonQuery();
                TempData["Alert"] = "Book deleted successfully.";
            }
            catch { TempData["Alert"] = "An unexpected error occurred."; }
            return RedirectToPage();
        }

        private BookItem? GetBookById(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM book_master_tbl WHERE book_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int actual = 0, current = 0;
                    int.TryParse(dr["actual_stock"]?.ToString(), out actual);
                    int.TryParse(dr["current_stock"]?.ToString(), out current);
                    return new BookItem
                    {
                        BookId = dr["book_id"].ToString()!,
                        BookName = dr["book_name"].ToString()!,
                        AuthorName = dr["author_name"].ToString()!,
                        PublisherName = dr["publisher_name"].ToString()!,
                        Genre = dr["genre"].ToString()!,
                        Language = dr["language"].ToString()!,
                        Edition = dr["edition"].ToString()!,
                        BookCost = dr["book_cost"].ToString()!,
                        NoOfPages = dr["no_of_pages"].ToString()!,
                        BookDescription = dr["book_description"].ToString()!,
                        PublishDate = dr["publish_date"]?.ToString() ?? "",
                        ActualStock = actual.ToString(),
                        CurrentStock = current.ToString(),
                        IssuedBooks = (actual - current).ToString()
                    };
                }
            }
            catch { }
            return null;
        }

        private bool BookExists(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM book_master_tbl WHERE book_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }

        private List<BookItem> LoadBooks()
        {
            var list = new List<BookItem>();
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM book_master_tbl", con);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new BookItem
                    {
                        BookId = dr["book_id"].ToString()!,
                        BookName = dr["book_name"].ToString()!,
                        AuthorName = dr["author_name"].ToString()!,
                        Genre = dr["genre"].ToString()!,
                        Language = dr["language"].ToString()!,
                        CurrentStock = dr["current_stock"]?.ToString() ?? ""
                    });
            }
            catch { }
            return list;
        }

        private void PopulateDropdowns()
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                con.Open();
                using (var cmd = new SqlCommand("SELECT author_name FROM author_master_tbl", con))
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read()) Authors.Add(dr["author_name"].ToString()!);

                using (var cmd = new SqlCommand("SELECT publisher_name FROM publisher_master_tbl", con))
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read()) Publishers.Add(dr["publisher_name"].ToString()!);
            }
            catch { }
        }
    }
}
