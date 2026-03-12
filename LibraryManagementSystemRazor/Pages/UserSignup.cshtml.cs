using LibraryManagementSystemRazor.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class UserSignupModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public UserSignupModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string Dob { get; set; } = "";
        [BindProperty] public string ContactNo { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string City { get; set; } = "";
        [BindProperty] public string Pincode { get; set; } = "";
        [BindProperty] public string FullAddress { get; set; } = "";
        [BindProperty] public string MemberId { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";

        public string Message { get; set; } = "";
        public string MessageCss { get; set; } = "text-info";

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Dob) ||
                string.IsNullOrWhiteSpace(ContactNo) || string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(City) || string.IsNullOrWhiteSpace(Pincode) ||
                string.IsNullOrWhiteSpace(FullAddress) || string.IsNullOrWhiteSpace(MemberId) ||
                string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please fill all required fields.";
                MessageCss = "text-danger";
                return Page();
            }

            if (MemberExists(MemberId))
            {
                Message = "Member already exists with this Member ID, try another ID.";
                MessageCss = "text-danger";
                return Page();
            }

            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                con.Open();
                const string sql = "INSERT INTO member_master_tbl (full_name, dob, contact_no, email, city, pincode, full_address, member_id, password) " +
                                   "VALUES (@full_name, @dob, @contact_no, @email, @city, @pincode, @full_address, @member_id, @password)";
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@full_name", FullName);
                cmd.Parameters.AddWithValue("@dob", Dob);
                cmd.Parameters.AddWithValue("@contact_no", ContactNo);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@city", City);
                cmd.Parameters.AddWithValue("@pincode", Pincode);
                cmd.Parameters.AddWithValue("@full_address", FullAddress);
                cmd.Parameters.AddWithValue("@member_id", MemberId);
                cmd.Parameters.AddWithValue("@password", PasswordHelper.HashPassword(Password));
                cmd.ExecuteNonQuery();

                Message = "Sign up successful! You can now login.";
                MessageCss = "text-success";
            }
            catch
            {
                Message = "An unexpected error occurred. Please try again later.";
                MessageCss = "text-danger";
            }

            return Page();
        }

        private bool MemberExists(string memberId)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM member_master_tbl WHERE member_id = @member_id", con);
                cmd.Parameters.AddWithValue("@member_id", memberId);
                con.Open();
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }
    }
}
