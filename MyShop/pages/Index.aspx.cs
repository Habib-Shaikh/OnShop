using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.Pages
{
    public partial class Index : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path).ToLower();
            username = SessionManager.Username;

            if (!SessionManager.IsLoggedIn)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Role-based access
            if (SessionManager.UserRole == "Admin")
            {
                pnlAdmin.Visible = true;
                pnlUser.Visible = false;
            }
            else if (SessionManager.UserRole == "User")
            {
                pnlAdmin.Visible = false;
                pnlUser.Visible = true;
                if (!IsPostBack)
                {
                    LoadProducts();
                }
            }

        }

        private void LoadProducts()
        {
            Product objProduct = new Product();

            List<Product> lstProducts = ManageProductDetails.FetchProducts(objProduct);

            if (lstProducts != null && lstProducts.Count > 0)
            {
                rptProducts.DataSource = lstProducts;
                rptProducts.DataBind();
                lblNoProducts.Visible = false;
            }
            else
            {
                lblNoProducts.Visible = true;
            }


        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);
            // Get the hidden field values
            string name = ((HiddenField)e.Item.FindControl("hdnProductName")).Value;
            string price = ((HiddenField)e.Item.FindControl("hdnProductPrice")).Value;
            string imageUrl = ((HiddenField)e.Item.FindControl("hdnProductImage")).Value;

            if (e.CommandName == "AddToCart")
            {
                // Example: build a product object
                Product selectedProduct = new Product
                {
                    ProductKey = productId,
                    ProductName = name,
                    Price = Convert.ToDecimal(price),
                    ImageURl = imageUrl
                };
                int retValue = ManageProductDetails.ProductAddToCartDb(selectedProduct, username);
                if (retValue == 1)
                {
                    Response.Redirect("Cart.aspx");
                }
                else
                {
                    //lblMessage.Text = "❌ Error adding product to cart. Please try again.";
                }
                // 🛒 Logic for adding product to cart
                // Example: Session or Database logic

            }
            else if (e.CommandName == "BuyNow")
            {
                // 💳 Logic for buy now
                // Example: Redirect to Checkout page with product ID
                Response.Redirect($"Checkout.aspx?ProductId={productId}");
            }
        }
    }
}