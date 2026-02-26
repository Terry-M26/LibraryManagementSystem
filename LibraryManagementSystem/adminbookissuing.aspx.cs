using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Configuration;

namespace LibraryManagementSystem
{
    public partial class adminbookissuing : Page
    {
        // Retrieve the connection string from the web.config file
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadIssuedBooks();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bookId = TextBox1.Text.Trim();
            if (!string.IsNullOrEmpty(bookId))
            {
                GetBookName(bookId);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string memberId = TextBox2.Text.Trim();
            string bookId = TextBox1.Text.Trim();
            string startDate = TextBox5.Text.Trim();
            string endDate = TextBox6.Text.Trim();

            if (!string.IsNullOrEmpty(memberId) && !string.IsNullOrEmpty(bookId))
            {
                IssueBook(memberId, bookId, startDate, endDate);
                LoadIssuedBooks();
            }
        }

        private void GetBookName(string bookId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT book_name FROM book_master_tbl WHERE book_id = @bookId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                reader.Close();
            }
        }

        private void IssueBook(string memberId, string bookId, string startDate, string endDate)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO book_issue_tbl (member_id, book_id, issue_date, due_date) " +
                               "VALUES (@memberId, @bookId, @issueDate, @dueDate)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@memberId", memberId);
                cmd.Parameters.AddWithValue("@bookId", bookId);
                cmd.Parameters.AddWithValue("@issueDate", DateTime.Parse(startDate));
                cmd.Parameters.AddWithValue("@dueDate", DateTime.Parse(endDate));

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadIssuedBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM book_issue_tbl";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}
