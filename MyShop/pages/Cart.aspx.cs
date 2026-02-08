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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button btnDelete = (Button)sender;
            int productKey = 0;
            if (int.TryParse(btnDelete.CommandArgument, out productKey))
            {
                // Call the delete method
                int retVal = ManageProductDetails.DeleteProductFromCart(productKey, username);

                if (retVal == 1)
                {
                    // Reload cart after deletion
                    LoadCartProducts();
                }
            }
        }
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            // Redirect to the checkout page
            Response.Redirect("Checkout.aspx");
        }

    }
}