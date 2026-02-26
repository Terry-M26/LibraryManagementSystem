using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using LibraryManagementSystem;

namespace WebApplication3
{
    public partial class usersignup : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Retrieve data from form fields
            string fullName = TextBox1.Text.Trim();
            string dob = TextBox2.Text.Trim();
            string contactNo = TextBox3.Text.Trim();
            string emailId = TextBox4.Text.Trim();
            string city = TextBox6.Text.Trim();
            string pincode = TextBox7.Text.Trim();
            string address = TextBox5.Text.Trim();
            string memberId = TextBox8.Text.Trim();
            string password = TextBox9.Text.Trim();

            // Validate input data
            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(dob) ||
                string.IsNullOrEmpty(contactNo) ||
                string.IsNullOrEmpty(emailId) ||
                string.IsNullOrEmpty(city) ||
                string.IsNullOrEmpty(pincode) ||
                string.IsNullOrEmpty(address) ||
                string.IsNullOrEmpty(memberId) ||
                string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please fill all required fields.";
                lblMessage.CssClass = "text-danger";
                return;
            }

            // Check if member already exists
            if (checkMemberExists(memberId))
            {
                lblMessage.Text = "Member Already Exist with this Member ID, try other ID";
                lblMessage.CssClass = "text-danger";
                return;
            }

            // Insert data into database
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    // Insert into member_master_tbl
                    string insertMemberQuery = "INSERT INTO member_master_tbl (full_name, dob, contact_no, email, city, pincode, full_address, member_id, password) " +
                                               "VALUES (@full_name, @dob, @contact_no, @email, @city, @pincode, @full_address, @member_id, @password)";

                    using (SqlCommand cmd = new SqlCommand(insertMemberQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@dob", dob);
                        cmd.Parameters.AddWithValue("@contact_no", contactNo);
                        cmd.Parameters.AddWithValue("@email", emailId);
                        cmd.Parameters.AddWithValue("@city", city);
                        cmd.Parameters.AddWithValue("@pincode", pincode);
                        cmd.Parameters.AddWithValue("@full_address", address);
                        cmd.Parameters.AddWithValue("@member_id", memberId);
                        // Password is hashed with a random salt before storage
                        cmd.Parameters.AddWithValue("@password", PasswordHelper.HashPassword(password));

                        cmd.ExecuteNonQuery();
                    }

                    
                }

                lblMessage.Text = "Sign up successful!";
                lblMessage.CssClass = "text-success";
                // Optionally redirect to another page
                // Response.Redirect("success.aspx");
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                lblMessage.Text = "An unexpected error occurred. Please try again later.";
                lblMessage.CssClass = "text-danger";
            }
        }

        // Method to check if a member already exists
        bool checkMemberExists(string memberId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    string query = "SELECT COUNT(*) FROM member_master_tbl WHERE member_id = @member_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@member_id", memberId);

                        con.Open();
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                lblMessage.Text = "An unexpected error occurred. Please try again later.";
                lblMessage.CssClass = "text-danger";
                return false;
            }
        }
    }
}
