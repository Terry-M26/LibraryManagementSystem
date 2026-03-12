using LibraryManagementSystemRazor.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class AdminLoginModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminLoginModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string AdminId { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        public string Message { get; set; } = "";

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
                return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(AdminId) || string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please enter both Admin ID and Password.";
                return Page();
            }

            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT username, password FROM admin_login_tbl WHERE username = @username", con);
                cmd.Parameters.AddWithValue("@username", AdminId);
                con.Open();
                using var dr = cmd.ExecuteReader();

                if (dr.HasRows && dr.Read())
                {
                    string storedHash = dr["password"].ToString()!;
                    if (PasswordHelper.VerifyPassword(Password, storedHash))
                    {
                        HttpContext.Session.SetString("username", dr["username"].ToString()!);
                        HttpContext.Session.SetString("role", "admin");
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
