using System;
using System.Web.UI.WebControls;

namespace LibraryManagementSystem
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load data on initial page load
                BindGridView();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Bind data to GridView based on search criteria
            BindGridView();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            // Clear the search text and show all records
            txtSearch.Text = string.Empty;
            BindGridView();
        }

        private void BindGridView()
        {
            // Define search criteria
            string searchText = txtSearch.Text.Trim();
            string query = "SELECT * FROM [book_master_tbl]";

            // If there is a search term, append WHERE clause to the query
            if (!string.IsNullOrEmpty(searchText))
            {
                query += " WHERE book_id LIKE '%' + @searchText + '%' " +
                         "OR book_name LIKE '%' + @searchText + '%' " +
                         "OR author_name LIKE '%' + @searchText + '%' " +
                         "OR publisher_name LIKE '%' + @searchText + '%' " +
                         "OR genre LIKE '%' + @searchText + '%'";
            }

            // Set the SelectCommand of the SqlDataSource
            SqlDataSource1.SelectCommand = query;

            // Add parameter to prevent SQL injection
            SqlDataSource1.SelectParameters.Clear();
            if (!string.IsNullOrEmpty(searchText))
            {
                SqlDataSource1.SelectParameters.Add("searchText", searchText);
            }

            // Rebind GridView with filtered data
            GridView1.DataBind();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Trigger search when text is changed
            BindGridView();
        }
    }
}
