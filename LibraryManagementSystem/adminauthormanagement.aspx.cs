using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace WebApplication3
{

    public partial class adminauthormanagement : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAuthorGridView();
            }
        }

        // Add button click
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (checkIfAuthorExists())
            {
                Response.Write("<script>alert('Author with this ID already exists. You cannot add another Author with the same Author ID.');</script>");
            }
            else
            {
                addNewAuthor();
            }
        }

        // Update button click
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (checkIfAuthorExists())
            {
                updateAuthor();
            }
            else
            {
                Response.Write("<script>alert('Author does not exist');</script>");
            }
        }

        // Delete button click
        protected void Button4_Click(object sender, EventArgs e)
        {
            if (checkIfAuthorExists())
            {
                deleteAuthor();
            }
            else
            {
                Response.Write("<script>alert('Author does not exist');</script>");
            }
        }

        // GO button click
        protected void Button1_Click(object sender, EventArgs e)
        {
            getAuthorByID();
        }

        // User-defined functions
        void getAuthorByID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM author_master_tbl WHERE author_id=@author_id", con);
                    cmd.Parameters.AddWithValue("@author_id", TextBox1.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count >= 1)
                    {
                        TextBox2.Text = dt.Rows[0]["author_name"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid Author ID');</script>");
                    }
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void deleteAuthor()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM author_master_tbl WHERE author_id=@author_id", con);
                    cmd.Parameters.AddWithValue("@author_id", TextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Author Deleted Successfully');</script>");
                    clearForm();
                    BindAuthorGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void updateAuthor()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE author_master_tbl SET author_name=@author_name WHERE author_id=@author_id", con);
                    cmd.Parameters.AddWithValue("@author_name", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@author_id", TextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Author Updated Successfully');</script>");
                    clearForm();
                    BindAuthorGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        void addNewAuthor()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO author_master_tbl (author_id, author_name) VALUES (@author_id, @author_name)", con);
                    cmd.Parameters.AddWithValue("@author_id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@author_name", TextBox2.Text.Trim());

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Author added Successfully');</script>");
                    clearForm();
                    BindAuthorGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        bool checkIfAuthorExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM author_master_tbl WHERE author_id=@author_id", con);
                    cmd.Parameters.AddWithValue("@author_id", TextBox1.Text.Trim());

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

        void clearForm()
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
        }

        void BindAuthorGridView()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM author_master_tbl", con);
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
