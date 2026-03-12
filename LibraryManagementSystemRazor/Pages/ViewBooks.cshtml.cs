using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class BookItem
    {
        public string BookId { get; set; } = "";
        public string BookName { get; set; } = "";
        public string AuthorName { get; set; } = "";
        public string PublisherName { get; set; } = "";
        public string Genre { get; set; } = "";
        public string Language { get; set; } = "";
        public string Edition { get; set; } = "";
        public string BookCost { get; set; } = "";
        public string NoOfPages { get; set; } = "";
        public string BookDescription { get; set; } = "";
        public string PublishDate { get; set; } = "";
        public string ActualStock { get; set; } = "";
        public string CurrentStock { get; set; } = "";
        public string IssuedBooks { get; set; } = "";
    }

    public class ViewBooksModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public ViewBooksModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty(SupportsGet = true)]
        public string SearchText { get; set; } = "";

        public List<BookItem> Books { get; set; } = new();

        public void OnGet()
        {
            Books = LoadBooks(SearchText);
        }

        private List<BookItem> LoadBooks(string search)
        {
            var list = new List<BookItem>();
            try
            {
                string query = "SELECT * FROM book_master_tbl";
                if (!string.IsNullOrWhiteSpace(search))
                    query += " WHERE book_id LIKE '%' + @s + '%' OR book_name LIKE '%' + @s + '%' " +
                             "OR author_name LIKE '%' + @s + '%' OR publisher_name LIKE '%' + @s + '%' " +
                             "OR genre LIKE '%' + @s + '%'";

                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand(query, con);
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.AddWithValue("@s", search);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new BookItem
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
                        BookDescription = dr["book_description"].ToString()!
                    });
                }
            }
            catch { }
            return list;
        }
    }
}
