using System;

namespace LibraryManagementSystem
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["role"] as string;
            string username = Session["username"] as string;
            bool isLoggedIn = !string.IsNullOrWhiteSpace(role) && !string.IsNullOrWhiteSpace(username);
            bool isUser = string.Equals(role, "user", StringComparison.OrdinalIgnoreCase);
            bool isAdmin = string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase);

            // Navbar controls
            LinkButton1.Visible = !isLoggedIn;  // Login
            LinkButton2.Visible = !isLoggedIn;  // Sign Up
            LinkButton3.Visible = isLoggedIn;   // Logout
            LinkButton7.Visible = isLoggedIn;   // Member greeting
            if (isLoggedIn) LinkButton7.Text = "<i class='fas fa-user me-1'></i> Hello, " + username;

            // Footer controls
            lnkFooterSignUp.Visible = !isLoggedIn;
            LinkButton6.Visible = !isLoggedIn;  // Admin Login

            // Admin-only links
            LinkButton11.Visible = isAdmin;
            LinkButton12.Visible = isAdmin;
            LinkButton8.Visible = isAdmin;
            LinkButton9.Visible = isAdmin;
            LinkButton13.Visible = isAdmin;

            // Clear invalid sessions
            if (isLoggedIn && !isUser && !isAdmin) Session.Clear();
        }

        protected void LinkButton6_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminlogin.aspx");
        }

        protected void LinkButton11_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminauthormanagement.aspx");
        }

        protected void LinkButton12_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminpublishermanagement.aspx");
        }

        protected void LinkButton8_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminbookinventory.aspx");
        }

        protected void LinkButton9_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminbookissuing.aspx");
        }


        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Response.Redirect("viewbooks.aspx");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("userlogin.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("usersignup.aspx");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("homepage.aspx");
        }

        protected void LinkButton13_Click(object sender, EventArgs e)
        {
            Response.Redirect("adminusermanagement.aspx");
        }

        protected void LinkButton7_Click(object sender, EventArgs e)
        {
            // Redirect to the member page or perform the required action
        }
    }
}
