using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using LibraryManagementSystem;

namespace WebApplication3
{
    public partial class userlogin : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // User login
        protected void Button1_Click(object sender, EventArgs e)
        {
            string memberId = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(memberId) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both Member ID and Password.";
                lblMessage.CssClass = "text-danger";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    // Fetch the stored hash and user details by member_id only
                    string query = "SELECT full_name, password FROM member_master_tbl WHERE member_id = @member_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@member_id", memberId);

                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.HasRows)
                        {
                            dr.Read();
                            string storedHash = dr["password"].ToString();

                            // Verify the entered password against the stored hash
                            if (PasswordHelper.VerifyPassword(password, storedHash))
                            {
                                string fullName = dr["full_name"].ToString();

                                Session["username"] = fullName;
                                Session["memberId"] = memberId;
                                Session["role"] = "user";

                                Response.Redirect("homepage.aspx");
                            }
                            else
                            {
                                lblMessage.Text = "Invalid credentials.";
                                lblMessage.CssClass = "text-danger";
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Invalid credentials.";
                            lblMessage.CssClass = "text-danger";
                        }
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                lblMessage.Text = "An unexpected error occurred. Please try again later.";
                lblMessage.CssClass = "text-danger";
            }
        }
    }
}
