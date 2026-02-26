using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibraryManagementSystem
{
    public partial class adminlogin : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] != null)
            {
                Response.Redirect("homepage.aspx"); // Redirect if already logged in
            }
        }

        // Login button click event
        protected void Button1_Click(object sender, EventArgs e)
        {
            string adminId = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(adminId) || string.IsNullOrEmpty(password))
            {
                Response.Write("<script>alert('Please enter both Admin ID and Password.');</script>");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    // Fetch the stored hash by username only
                    string query = "SELECT username, password FROM admin_login_tbl WHERE username = @username";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", adminId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                dr.Read();
                                string storedHash = dr["password"].ToString();

                                // Verify the entered password against the stored hash
                                if (PasswordHelper.VerifyPassword(password, storedHash))
                                {
                                    Session["username"] = dr["username"].ToString();
                                    Session["role"] = "admin";
                                    Response.Redirect("homepage.aspx");
                                }
                                else
                                {
                                    Response.Write("<script>alert('Invalid credentials');</script>");
                                }
                            }
                            else
                            {
                                Response.Write("<script>alert('Invalid credentials');</script>");
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }
    }
}
