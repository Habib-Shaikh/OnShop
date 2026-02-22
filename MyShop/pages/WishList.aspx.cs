using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages
{
    public partial class WishList : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            username = SessionManager.Username;
            if (!IsPostBack)
            {
                BindWishlist();
            }
        }

        private void BindWishlist()
        {
            //string username = Session["Username"]?.ToString();

            if (string.IsNullOrEmpty(username))
                return;

            List<Product> list = ManageProductDetails.GetWishlist(username);

            if (list.Count > 0)
            {
                rptWishlist.DataSource = list;
                rptWishlist.DataBind();
                lblEmpty.Visible = false;
            }
            else
            {
                rptWishlist.DataSource = null;
                rptWishlist.DataBind();
                lblEmpty.Visible = true;
            }
        }

        protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                int productId = Convert.ToInt32(e.CommandArgument);

                ManageProductDetails.DeleteWishlist(username,productId);

                BindWishlist();
            }
        }
    }
}