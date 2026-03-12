using LibraryManagementSystemRazor.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class UserLoginModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public UserLoginModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty]
        public string MemberId { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string Message { get; set; } = "";

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
                return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(MemberId) || string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please enter both Member ID and Password.";
                return Page();
            }

            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT full_name, password FROM member_master_tbl WHERE member_id = @member_id", con);
                cmd.Parameters.AddWithValue("@member_id", MemberId);
                con.Open();
                using var dr = cmd.ExecuteReader();

                if (dr.HasRows && dr.Read())
                {
                    string storedHash = dr["password"].ToString()!;
                    if (PasswordHelper.VerifyPassword(Password, storedHash))
                    {
                        HttpContext.Session.SetString("username", dr["full_name"].ToString()!);
                        HttpContext.Session.SetString("memberId", MemberId);
                        HttpContext.Session.SetString("role", "user");
                        return RedirectToPage("/Index");
                    }
                }

                Message = "Invalid credentials.";
            }
            catch
            {
                Message = "An unexpected error occurred. Please try again later.";
            }

            return Page();
        }
    }
}
