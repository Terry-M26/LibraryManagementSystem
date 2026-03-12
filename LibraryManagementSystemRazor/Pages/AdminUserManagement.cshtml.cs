using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class MemberItem
    {
        public string MemberId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Dob { get; set; } = "";
        public string ContactNo { get; set; } = "";
        public string Email { get; set; } = "";
        public string City { get; set; } = "";
        public string Pincode { get; set; } = "";
        public string FullAddress { get; set; } = "";
    }

    public class AdminUserManagementModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminUserManagementModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string SearchId { get; set; } = "";

        public MemberItem? FoundMember { get; set; }
        public string Message { get; set; } = "";
        public List<MemberItem> Members { get; set; } = new();

        public void OnGet() => Members = LoadMembers();

        public IActionResult OnPostSearch()
        {
            Members = LoadMembers();
            FoundMember = GetMemberById(SearchId);
            if (FoundMember == null)
                Message = "No member found with this ID.";
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            if (!MemberExists(SearchId))
            {
                TempData["Alert"] = "Invalid Member ID.";
                return RedirectToPage();
            }
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("DELETE FROM member_master_tbl WHERE member_id=@id", con);
                cmd.Parameters.AddWithValue("@id", SearchId);
                con.Open();
                cmd.ExecuteNonQuery();
                TempData["Alert"] = "Member deleted successfully.";
            }
            catch
            {
                TempData["Alert"] = "An unexpected error occurred.";
            }
            return RedirectToPage();
        }

        private MemberItem? GetMemberById(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM member_master_tbl WHERE member_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new MemberItem
                    {
                        MemberId = dr["member_id"].ToString()!,
                        FullName = dr["full_name"].ToString()!,
                        Dob = dr["dob"]?.ToString() ?? "",
                        ContactNo = dr["contact_no"].ToString()!,
                        Email = dr["email"].ToString()!,
                        City = dr["city"].ToString()!,
                        Pincode = dr["pincode"].ToString()!,
                        FullAddress = dr["full_address"].ToString()!
                    };
            }
            catch { }
            return null;
        }

        private bool MemberExists(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM member_master_tbl WHERE member_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }

        private List<MemberItem> LoadMembers()
        {
            var list = new List<MemberItem>();
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM member_master_tbl", con);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new MemberItem
                    {
                        MemberId = dr["member_id"].ToString()!,
                        FullName = dr["full_name"].ToString()!,
                        ContactNo = dr["contact_no"].ToString()!,
                        Email = dr["email"].ToString()!,
                        City = dr["city"].ToString()!
                    });
            }
            catch { }
            return list;
        }
    }
}
