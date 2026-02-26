using System;
using System.Web.UI;

namespace LibraryManagementSystem
{
    public partial class homepage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isLoggedIn = Session["role"] != null;
            
            btnJoinNow.Visible = !isLoggedIn;
            ctaSection.Visible = !isLoggedIn;
        }
    }
}