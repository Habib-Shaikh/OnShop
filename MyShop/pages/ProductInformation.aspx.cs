using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages
{
    public partial class ProductInformation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Safely read query string
                string productKey = Request.QueryString["ProductKey"];

                if (!string.IsNullOrEmpty(productKey))
                {
                    int key = Convert.ToInt32(productKey);
                    // Now you can use it for fetching details from DB
                    DataTable dtSingleProductDetails = ManageProductDetails.LoadProductDetails(key);
                    if (dtSingleProductDetails != null && dtSingleProductDetails.Rows.Count > 0)
                    {
                        DataRow dr = dtSingleProductDetails.Rows[0];




                        string imageUrl = dtSingleProductDetails.Rows[0]["ImageURl"].ToString();
                        imgProduct.ImageUrl = ResolveUrl(imageUrl);

                        lblProductName.Text = dtSingleProductDetails.Rows[0]["ProductName"].ToString();
                        lblBrand.Text = dtSingleProductDetails.Rows[0]["Brand"].ToString();
                        lblProductKey.Text = dtSingleProductDetails.Rows[0]["ProductKey"].ToString();
                        lblDescription.Text = dtSingleProductDetails.Rows[0]["ProductDescription"].ToString();
                        lblCategory.Text = dtSingleProductDetails.Rows[0]["Category"].ToString();
                        lblPrice.Text = dtSingleProductDetails.Rows[0]["Price"].ToString();
                        lblDiscountPrice.Text = dtSingleProductDetails.Rows[0]["DiscountedPrice"].ToString();
                        btnAddToCart.CommandArgument = key.ToString();



                        //string imageUrl = dr["ImageURl"].ToString();
                        //imgProduct.ImageUrl = ResolveUrl(imageUrl);
                        //lblProductName.Text = dr["ProductName"].ToString();
                        //lblBrand.Text = dr["Brand"].ToString();
                        //lblProductKey.Text = dr["ProductKey"].ToString();
                        //lblDescription.Text = dr["ProductDescription"].ToString();
                        //lblCategory.Text = dr["Category"].ToString();
                        //lblPrice.Text = dr["Price"].ToString();
                        //lblDiscountPrice.Text = dr["DiscountedPrice"].ToString();
                        //btnAddToCart.CommandArgument = key.ToString();

                    }
                    else
                    {
                        Response.Write("<h3>No product details found.</h3>");
                    }
                }
                else
                {
                    // Optional: handle missing key
                    Response.Write("<h3>Invalid or missing Product Key</h3>");
                }
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int productKey = 0;
            int.TryParse(btn.CommandArgument, out productKey);

            string username = SessionManager.Username;

            if (string.IsNullOrEmpty(username) || productKey == 0)
                return;

            // Find controls inside repeater/datlist row
            var container = btn.NamingContainer;

            var hdnName = container.FindControl("hdnProductName") as HiddenField;
            var hdnPrice = container.FindControl("hdnProductPrice") as HiddenField;
            var hdnImage = container.FindControl("hdnProductImage") as HiddenField;

            Product selectedProduct = new Product
            {
                ProductKey = productKey,
                ProductName = hdnName?.Value,
                Price = Convert.ToDecimal(hdnPrice?.Value),
                ImageURl = hdnImage?.Value
            };

            int retVal = ManageProductDetails.ProductAddToCartDb(selectedProduct, username);

            if (retVal == 1)
            {
                lblMessage.Text = "Product added to cart";
                Response.Redirect("Cart.aspx");

            }
            else
            {
                lblMessage.Text = "Failed to add product";
            }
        }

    }
}