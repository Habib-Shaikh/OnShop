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
    public partial class Cart : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path).ToLower();
            username = SessionManager.Username;

            AuthManager.EnsureRole("User");

            if (!IsPostBack)
            {
                LoadCartProducts();

            }

        }

        private void LoadCartProducts()
        {
            Product objProduct = new Product();
            List<Product> products = ManageProductDetails.FetchProductAddToCartDb(objProduct, username);

            gvCartProducts.DataSource = products;
            gvCartProducts.DataBind();

        }

    }
}