using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystemRazor.Pages
{
    public class PublisherItem
    {
        public string PublisherId { get; set; } = "";
        public string PublisherName { get; set; } = "";
    }

    public class AdminPublisherManagementModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public AdminPublisherManagementModel(IConfiguration configuration) => _configuration = configuration;

        [BindProperty] public string PublisherId { get; set; } = "";
        [BindProperty] public string PublisherName { get; set; } = "";
        public string Message { get; set; } = "";
        public string MessageType { get; set; } = "info";
        public List<PublisherItem> Publishers { get; set; } = new();

        public void OnGet() => Publishers = LoadPublishers();

        public IActionResult OnPostSearch()
        {
            Publishers = LoadPublishers();
            var pub = GetPublisherById(PublisherId);
            if (pub != null)
                PublisherName = pub.PublisherName;
            else
                Message = "Invalid Publisher ID.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (PublisherExists(PublisherId))
            {
                TempData["Alert"] = "Publisher with this ID already exists.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("INSERT INTO publisher_master_tbl (publisher_id, publisher_name) VALUES (@id, @name)", con);
                    cmd.Parameters.AddWithValue("@id", PublisherId);
                    cmd.Parameters.AddWithValue("@name", PublisherName);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Publisher added successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate()
        {
            if (!PublisherExists(PublisherId))
            {
                TempData["Alert"] = "Publisher does not exist.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("UPDATE publisher_master_tbl SET publisher_name=@name WHERE publisher_id=@id", con);
                    cmd.Parameters.AddWithValue("@name", PublisherName);
                    cmd.Parameters.AddWithValue("@id", PublisherId);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Publisher updated successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete()
        {
            if (!PublisherExists(PublisherId))
            {
                TempData["Alert"] = "Publisher does not exist.";
            }
            else
            {
                try
                {
                    using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                    using var cmd = new SqlCommand("DELETE FROM publisher_master_tbl WHERE publisher_id=@id", con);
                    cmd.Parameters.AddWithValue("@id", PublisherId);
                    con.Open(); cmd.ExecuteNonQuery();
                    TempData["Alert"] = "Publisher deleted successfully.";
                }
                catch { TempData["Alert"] = "An unexpected error occurred."; }
            }
            return RedirectToPage();
        }

        private PublisherItem? GetPublisherById(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM publisher_master_tbl WHERE publisher_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    return new PublisherItem { PublisherId = dr["publisher_id"].ToString()!, PublisherName = dr["publisher_name"].ToString()! };
            }
            catch { }
            return null;
        }

        private bool PublisherExists(string id)
        {
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM publisher_master_tbl WHERE publisher_id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }

        private List<PublisherItem> LoadPublishers()
        {
            var list = new List<PublisherItem>();
            try
            {
                using var con = new SqlConnection(_configuration.GetConnectionString("con"));
                using var cmd = new SqlCommand("SELECT * FROM publisher_master_tbl", con);
                con.Open();
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new PublisherItem { PublisherId = dr["publisher_id"].ToString()!, PublisherName = dr["publisher_name"].ToString()! });
            }
            catch { }
            return list;
        }
    }
}
