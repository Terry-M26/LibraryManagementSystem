using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagementSystemRazor.Pages
{
    public class IndexModel : PageModel
    {
        public bool IsLoggedIn { get; private set; }

        public void OnGet()
        {
            var role = HttpContext.Session.GetString("role") ?? "";
            var username = HttpContext.Session.GetString("username") ?? "";
            IsLoggedIn = !string.IsNullOrWhiteSpace(role) && !string.IsNullOrWhiteSpace(username);
        }
    }
}
