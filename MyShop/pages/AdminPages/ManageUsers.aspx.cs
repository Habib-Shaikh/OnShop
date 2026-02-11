using MyShop.DAL;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages.AdminPages
{
    public partial class ManageUsers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }
        private void LoadUsers()
        {
            List<User> users = ManageUserDetails.FetchUsers();

            gvUsers.DataSource = users;
            gvUsers.DataBind();
        }
    }
}