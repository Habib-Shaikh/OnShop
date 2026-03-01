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
            var ds = ManageProductDetails.FetchProductAddToCartDb(objProduct, username);

            int countCartProducts= ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows.Count : 0;
            

            List<Product> lstCartProducts = new List<Product>();

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ds.Tables[0].AsEnumerable().ToList().ForEach(row =>
                {
                    lstCartProducts.Add(new Product
                    {
                        ProductKey = row.Field<int>("ProductKey"),
                        ProductName = row.Field<string>("ProductName"),
                        Price = row.Field<decimal>("Price"),
                        ImageURl = row.Field<string>("ImageURl"),
                        DiscountedPrice = row.Field<decimal>("DiscountedPrice"),
                        Quantity = row.Field<int>("Quantity"),
                        CreatedOn = row.Field<DateTime>("AddedCartFrom")
                    });
                });

                lblItemCount.Text = countCartProducts.ToString();
                lblItemCountForPriceSummary.Text = countCartProducts.ToString();

                rptCartProducts.DataSource = lstCartProducts;
                rptCartProducts.DataBind();


                decimal totalMRPPrice = lstCartProducts.Sum(x => x.Price);
                decimal totalDiscountedPrice = lstCartProducts.Sum(x => x.DiscountedPrice );
                 
                decimal savedAmount = totalDiscountedPrice;

                // Bind to labels (Formatted)
                lblTotalMRP.Text = totalMRPPrice.ToString("N2");
                lblDiscount.Text = totalDiscountedPrice.ToString("N2");
                lblTotalAmount.Text = (totalMRPPrice- totalDiscountedPrice).ToString("N2");
                lblSavedAmount.Text = savedAmount.ToString("N2");
            }
            else
            {
                rptCartProducts.DataSource = null;
                rptCartProducts.DataBind();

            }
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
                    //need to refresh the page

                    LoadCartProducts();
                }
            }
        }
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            // Redirect to the checkout page
            Response.Redirect("Checkout.aspx");
        }

        protected void rptCartProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Product product = (Product)e.Item.DataItem;

                DropDownList ddl = (DropDownList)e.Item.FindControl("ddlQty");

                if (ddl != null)
                {
                    ddl.SelectedValue = product.Quantity.ToString();
                }
            }
        }

        protected void ddlQty_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            RepeaterItem item = (RepeaterItem)ddl.NamingContainer;

            HiddenField hf = (HiddenField)item.FindControl("hfProductKey");

            int productKey = Convert.ToInt32(hf.Value);
            int newQty = Convert.ToInt32(ddl.SelectedValue);

            // Update in DB
            ManageProductDetails.UpdateCartQuantity(productKey, username, newQty);

            

            // Reload cart
            LoadCartProducts();
        }

    }
}