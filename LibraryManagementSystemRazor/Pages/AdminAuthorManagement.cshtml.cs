using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class AuthorItem
    {
        public string AuthorId { get; set; } = "";
        public string AuthorName { get; set; } = "";
    }

    public class AdminAuthorManagementModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminAuthorManagementModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string AuthorId { get; set; } = "";
        [BindProperty] public string AuthorName { get; set; } = "";
        public string Message { get; set; } = "";
        public string MessageType { get; set; } = "info";
        public List<AuthorItem> Authors { get; set; } = new();

        public void OnGet() => Authors = LoadAuthors();

        public IActionResult OnPostSearch()
        {
            Authors = LoadAuthors();
            var author = GetAuthorById(AuthorId);
            if (author != null)
                AuthorName = author.AuthorName;
            else
                Message = "Invalid Author ID.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (AuthorExists(AuthorId))
            {
                TempData["Alert"] = "Author with this ID already exists.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("INSERT INTO author_master_tbl (author_id, author_name) VALUES (@id, @name)", con);
                    cmd.Parameters.AddWithValue("@id", AuthorId);
                    cmd.Parameters.AddWithValue("@name", AuthorName);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Author added successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate()
        {
            if (!AuthorExists(AuthorId))
            {
                TempData["Alert"] = "Author does not exist.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("UPDATE author_master_tbl SET author_name=@name WHERE author_id=@id", con);
                    cmd.Parameters.AddWithValue("@name", AuthorName);
                    cmd.Parameters.AddWithValue("@id", AuthorId);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Author updated successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete()
        {
            if (!AuthorExists(AuthorId))
            {
                TempData["Alert"] = "Author does not exist.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("DELETE FROM author_master_tbl WHERE author_id=@id", con);
                    cmd.Parameters.AddWithValue("@id", AuthorId);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Author deleted successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        private AuthorItem? GetAuthorById(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM author_master_tbl WHERE author_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new AuthorItem { AuthorId = dr["author_id"].ToString()!, AuthorName = dr["author_name"].ToString()! };
            }
            catch { }
            return null;
        }

        private bool AuthorExists(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM author_master_tbl WHERE author_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }

        private List<AuthorItem> LoadAuthors()
        {
            var list = new List<AuthorItem>();
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM author_master_tbl", con);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new AuthorItem { AuthorId = dr["author_id"].ToString()!, AuthorName = dr["author_name"].ToString()! });
            }
            catch { }
            return list;
        }
    }
}
