using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace LibraryManagementSystem
{
    public partial class adminbookinventory : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBookGridView();
                PopulateDropdowns();
            }
        }

        // Add button click
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (checkIfBookExists())
            {
                Response.Write("<script>alert('Book with this ID already exists.');</script>");
            }
            else
            {
                addNewBook();
            }
        }

        // Update button click
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (checkIfBookExists())
            {
                updateBook();
            }
            else
            {
                Response.Write("<script>alert('Book with this ID does not exist.');</script>");
            }
        }

        // Delete button click
        protected void Button2_Click(object sender, EventArgs e)
        {
            if (checkIfBookExists())
            {
                deleteBook();
            }
            else
            {
                Response.Write("<script>alert('Book with this ID does not exist.');</script>");
            }
        }

        // GO button click
        protected void Button4_Click(object sender, EventArgs e)
        {
            getBookByID();
        }

        // Add new book to database
        void addNewBook()
        {
            try
            {
                // Prepare the genres list
                string genres = "";
                foreach (int i in ListBox1.GetSelectedIndices())
                {
                    genres += ListBox1.Items[i] + ",";
                }
                // Remove the trailing comma
                genres = genres.TrimEnd(',');

             

                // Open the database connection
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Define the SQL command for inserting the book details
                    string query = "INSERT INTO book_master_tbl(book_id, book_name, genre, author_name, publisher_name, language, edition, book_cost, no_of_pages, book_description) " +
                                   "VALUES(@book_id, @book_name, @genre, @author_name, @publisher_name, @language, @edition, @book_cost, @no_of_pages, @book_description)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@book_id", TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@book_name", TextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@genre", string.Join(",", ListBox1.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Value)));
                        cmd.Parameters.AddWithValue("@author_name", DropDownList3.SelectedItem.Value);
                        cmd.Parameters.AddWithValue("@publisher_name", DropDownList2.SelectedItem.Value);
                        cmd.Parameters.AddWithValue("@language", DropDownList1.SelectedItem.Value);
                        cmd.Parameters.AddWithValue("@edition", TextBox9.Text.Trim());
                        cmd.Parameters.AddWithValue("@book_cost", TextBox10.Text.Trim());
                        cmd.Parameters.AddWithValue("@no_of_pages", TextBox11.Text.Trim());
                        cmd.Parameters.AddWithValue("@book_description", TextBox6.Text.Trim());


                        // Execute the SQL command
                        cmd.ExecuteNonQuery();
                    }

                    // Close the connection
                    con.Close();
                }

                // Notify the user and refresh the GridView
                Response.Write("<script>alert('Book added successfully.');</script>");
                GridView1.DataBind();
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }


        // Update book details in database
        void updateBook()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE book_master_tbl SET book_name=@book_name, language=@language, publisher_name=@publisher_name, author_name=@author_name, publish_date=@publish_date, genre=@genre, edition=@edition, book_cost=@book_cost, no_of_pages=@no_of_pages, actual_stock=@actual_stock, current_stock=@current_stock, issued_books=@issued_books, book_description=@book_description WHERE book_id=@book_id", con);
                    cmd.Parameters.AddWithValue("@book_id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@book_name", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@language", DropDownList1.SelectedValue);
                    cmd.Parameters.AddWithValue("@publisher_name", DropDownList2.SelectedValue);
                    cmd.Parameters.AddWithValue("@author_name", DropDownList3.SelectedValue);
                    cmd.Parameters.AddWithValue("@publish_date", TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@genre", string.Join(",", ListBox1.Items.Cast<ListItem>().Where(i => i.Selected).Select(i => i.Value)));
                    cmd.Parameters.AddWithValue("@edition", TextBox9.Text.Trim());
                    cmd.Parameters.AddWithValue("@book_cost", TextBox10.Text.Trim());
                    cmd.Parameters.AddWithValue("@no_of_pages", TextBox11.Text.Trim());
                    cmd.Parameters.AddWithValue("@actual_stock", TextBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@current_stock", TextBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@issued_books", TextBox7.Text.Trim());
                    cmd.Parameters.AddWithValue("@book_description", TextBox6.Text.Trim());
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Book updated successfully.');</script>");
                    BindBookGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        // Delete book from database
        void deleteBook()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM book_master_tbl WHERE book_id=@book_id", con);
                    cmd.Parameters.AddWithValue("@book_id", TextBox1.Text.Trim());
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Book deleted successfully.');</script>");
                    BindBookGridView();
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
            }
        }

        // Check if book exists in database
        bool checkIfBookExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM book_master_tbl WHERE book_id=@book_id", con);
                    cmd.Parameters.AddWithValue("@book_id", TextBox1.Text.Trim());
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception)
            {
                // TODO: Log the exception details server-side for debugging
                Response.Write("<script>alert('An unexpected error occurred. Please try again later.');</script>");
                return false;
            }
        }


        void getBookByID()
        {
            try
            {
                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                SqlCommand cmd = new SqlCommand("SELECT * from book_master_tbl WHERE book_id='" + TextBox1.Text.Trim() + "';", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count >= 1)
                {
                    TextBox2.Text = dt.Rows[0]["book_name"].ToString();
                    TextBox3.Text = dt.Rows[0]["publish_date"].ToString();
                    TextBox9.Text = dt.Rows[0]["edition"].ToString();
                    TextBox10.Text = dt.Rows[0]["book_cost"].ToString().Trim();
                    TextBox11.Text = dt.Rows[0]["no_of_pages"].ToString().Trim();
                    TextBox4.Text = dt.Rows[0]["actual_stock"].ToString().Trim();
                    TextBox5.Text = dt.Rows[0]["current_stock"].ToString().Trim();
                    TextBox6.Text = dt.Rows[0]["book_description"].ToString();
                    TextBox7.Text = "" + (Convert.ToInt32(dt.Rows[0]["actual_stock"].ToString()) - Convert.ToInt32(dt.Rows[0]["current_stock"].ToString()));

                    DropDownList1.SelectedValue = dt.Rows[0]["language"].ToString().Trim();
                    DropDownList2.SelectedValue = dt.Rows[0]["publisher_name"].ToString().Trim();
                    DropDownList3.SelectedValue = dt.Rows[0]["author_name"].ToString().Trim();

                    ListBox1.ClearSelection();
                    string[] genre = dt.Rows[0]["genre"].ToString().Trim().Split(',');
                    for (int i = 0; i < genre.Length; i++)
                    {
                        for (int j = 0; j < ListBox1.Items.Count; j++)
                        {
                            if (ListBox1.Items[j].ToString() == genre[i])
                            {
                                ListBox1.Items[j].Selected = true;

                            }
                        }
                    }



                }
                else
                {
                    Response.Write("<script>alert('Invalid Book ID');</script>");
                }

            }
            catch (Exception)
            {
            }
        }


        // Bind GridView with book data
        void BindBookGridView()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM book_master_tbl", con);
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

        // Populate dropdown lists for publishers and authors
        void PopulateDropdowns()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();

                    // Populate Publisher Dropdown
                    SqlCommand cmdPublisher = new SqlCommand("SELECT publisher_name FROM publisher_master_tbl", con);
                    SqlDataAdapter daPublisher = new SqlDataAdapter(cmdPublisher);
                    DataTable dtPublisher = new DataTable();
                    daPublisher.Fill(dtPublisher);
                    DropDownList2.DataSource = dtPublisher;
                    DropDownList2.DataTextField = "publisher_name";
                    DropDownList2.DataValueField = "publisher_name";
                    DropDownList2.DataBind();
                    DropDownList2.Items.Insert(0, new ListItem("Select Publisher", "0"));

                    // Populate Author Dropdown
                    SqlCommand cmdAuthor = new SqlCommand("SELECT author_name FROM author_master_tbl", con);
                    SqlDataAdapter daAuthor = new SqlDataAdapter(cmdAuthor);
                    DataTable dtAuthor = new DataTable();
                    daAuthor.Fill(dtAuthor);
                    DropDownList3.DataSource = dtAuthor;
                    DropDownList3.DataTextField = "author_name";
                    DropDownList3.DataValueField = "author_name";
                    DropDownList3.DataBind();
                    DropDownList3.Items.Insert(0, new ListItem("Select Author", "0"));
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
