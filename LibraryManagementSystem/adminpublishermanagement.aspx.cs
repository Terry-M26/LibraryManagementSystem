using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibraryManagementSystem
{
    public partial class WebForm6 : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPublisherGridView();
            }
        }

        // Add button click
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (CheckIfPublisherExists())
            {
                Response.Write("<script>alert('Publisher with this ID already exists. You cannot add another Publisher with the same Publisher ID.');</script>");
            }
            else
            {
                AddNewPublisher();
            }
        }

        // Update button click
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (CheckIfPublisherExists())
            {
                UpdatePublisher();
            }
            else
            {
                Response.Write("<script>alert('Publisher does not exist');</script>");
            }
        }

        // Delete button click
        protected void Button4_Click(object sender, EventArgs e)
        {
            if (CheckIfPublisherExists())
            {
                DeletePublisher();
            }
            else
            {
                Response.Write("<script>alert('Publisher does not exist');</script>");
            }
        }

        // GO button click
        protected void Button1_Click(object sender, EventArgs e)
        {
            GetPublisherByID();
        }

        // User-defined functions
        void GetPublisherByID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM publisher_master_tbl WHERE publisher_id=@publisher_id", con);
                    cmd.Parameters.AddWithValue("@publisher_id", TextBox1.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count >= 1)
                    {
                        TextBox2.Text = dt.Rows[0]["publisher_name"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid Publisher ID');</script>");
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void DeletePublisher()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM publisher_master_tbl WHERE publisher_id=@publisher_id", con);
                    cmd.Parameters.AddWithValue("@publisher_id", TextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Publisher Deleted Successfully');</script>");
                    ClearForm();
                    BindPublisherGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void UpdatePublisher()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE publisher_master_tbl SET publisher_name=@publisher_name WHERE publisher_id=@publisher_id", con);
                    cmd.Parameters.AddWithValue("@publisher_name", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@publisher_id", TextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Publisher Updated Successfully');</script>");
                    ClearForm();
                    BindPublisherGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void AddNewPublisher()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO publisher_master_tbl (publisher_id, publisher_name) VALUES (@publisher_id, @publisher_name)", con);
                    cmd.Parameters.AddWithValue("@publisher_id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@publisher_name", TextBox2.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Publisher added Successfully');</script>");
                    ClearForm();
                    BindPublisherGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        bool CheckIfPublisherExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM publisher_master_tbl WHERE publisher_id=@publisher_id", con);
                    cmd.Parameters.AddWithValue("@publisher_id", TextBox1.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt.Rows.Count >= 1;
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
                return false;
            }
        }

        void ClearForm()
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
        }

        void BindPublisherGridView()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM publisher_master_tbl", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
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
