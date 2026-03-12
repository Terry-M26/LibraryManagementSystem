using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class IssuedBookItem
    {
        public string IssueId { get; set; } = "";
        public string MemberId { get; set; } = "";
        public string BookId { get; set; } = "";
        public string IssueDate { get; set; } = "";
        public string DueDate { get; set; } = "";
    }

    public class AdminBookIssuingModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminBookIssuingModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string BookId { get; set; } = "";
        [BindProperty] public string MemberId { get; set; } = "";
        [BindProperty] public string IssueDate { get; set; } = "";
        [BindProperty] public string DueDate { get; set; } = "";

        public List<IssuedBookItem> IssuedBooks { get; set; } = new();

        public void OnGet() => IssuedBooks = LoadIssuedBooks();

        public IActionResult OnPostIssue()
        {
            if (string.IsNullOrWhiteSpace(MemberId) || string.IsNullOrWhiteSpace(BookId))
            {
                TempData["Alert"] = "Please enter both Member ID and Book ID.";
                return RedirectToPage();
            }

            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                const string sql = "INSERT INTO book_issue_tbl (member_id, book_id, issue_date, due_date) VALUES (@memberId, @bookId, @issueDate, @dueDate)";
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@memberId", MemberId);
                cmd.Parameters.AddWithValue("@bookId", BookId);
                cmd.Parameters.AddWithValue("@issueDate", string.IsNullOrWhiteSpace(IssueDate) ? DBNull.Value : (object)DateTime.Parse(IssueDate));
                cmd.Parameters.AddWithValue("@dueDate", string.IsNullOrWhiteSpace(DueDate) ? DBNull.Value : (object)DateTime.Parse(DueDate));
                con.Open();
                cmd.ExecuteNonQuery();
                TempData["Alert"] = "Book issued successfully.";
            }
            catch
            {
                TempData["Alert"] = "An unexpected error occurred. Please try again later.";
            }

            return RedirectToPage();
        }

        private List<IssuedBookItem> LoadIssuedBooks()
        {
            var list = new List<IssuedBookItem>();
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM book_issue_tbl", con);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new IssuedBookItem
                    {
                        IssueId = dr["issue_id"]?.ToString() ?? "",
                        MemberId = dr["member_id"].ToString()!,
                        BookId = dr["book_id"].ToString()!,
                        IssueDate = dr["issue_date"]?.ToString() ?? "",
                        DueDate = dr["due_date"]?.ToString() ?? ""
                    });
            }
            catch { }
            return list;
        }
    }
}
