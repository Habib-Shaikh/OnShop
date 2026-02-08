using MyShop.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.Pages.MasterPages
{
    public partial class BaseMasterPage : System.Web.UI.MasterPage
    {
        #region "Declaration"
        public string username = string.Empty;
        public string userRole = string.Empty;
        #endregion

        public bool IsLoggedIn => Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];
        public string Username => Session["Username"] != null ? Session["Username"].ToString() : "";
        public string UserRole => Session["UserRole"] != null ? Session["UserRole"].ToString() : "";

        protected void Page_Load(object sender, EventArgs e)
        {
            username = Username;
        }


        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Login.aspx");
        }

      
    }



}