using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication3
{
    public partial class adminmembermanagement : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridView1.DataBind();
            }
        }

        // Go button
        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            getMemberByID();
        }

        // Delete button
        protected void Button2_Click(object sender, EventArgs e)
        {
            deleteMemberByID();
        }

        // Check if member exists
        bool checkIfMemberExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    string query = "SELECT COUNT(*) FROM member_master_tbl WHERE member_id = @MemberID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", TextBox1.Text.Trim());
                        int count = (int)cmd.ExecuteScalar();

                        return count > 0;
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
                return false;
            }
        }

        // Delete member by ID
        void deleteMemberByID()
        {
            if (checkIfMemberExists())
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strcon))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        string query = "DELETE FROM member_master_tbl WHERE member_id = @MemberID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@MemberID", TextBox1.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }

                        Response.Write("<script>alert('Member Deleted Successfully');</script>");
                        clearForm();
                        GridView1.DataBind();
                    }
                }
                catch (Exception)
                {
                    // TODO: Log the exception details server-side for debugging
                    Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Invalid Member ID');</script>");
            }
        }

        // Get member by ID
        void getMemberByID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    string query = "SELECT * FROM member_master_tbl WHERE member_id = @MemberID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", TextBox1.Text.Trim());
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    TextBox2.Text = dr["full_name"].ToString();
                                    TextBox8.Text = dr["dob"].ToString();
                                    TextBox3.Text = dr["contact_no"].ToString();
                                    TextBox4.Text = dr["email"].ToString();
                                    TextBox10.Text = dr["city"].ToString();
                                    TextBox11.Text = dr["pincode"].ToString();
                                    TextBox6.Text = dr["full_address"].ToString();
                                }
                            }
                            else
                            {
                                Response.Write("<script>alert('No member found with this ID');</script>");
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

        // Clear form fields
        void clearForm()
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox8.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox10.Text = "";
            TextBox11.Text = "";
            TextBox6.Text = "";
        }
    }
}
