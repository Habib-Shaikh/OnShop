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
    public partial class Checkout : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        List<int> lstCartItemKey = new List<int>();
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

            int countCartProducts = ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows.Count : 0;


            List<Product> lstCartProducts = new List<Product>();
            List<Address> lstAddress = new List<Address>();


            if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                ds.Tables[1].AsEnumerable().ToList().ForEach(row =>
                {
                    lstAddress.Add(new Address
                    {
                        FullName = row.Field<string>("FullName"),
                        AddressLine1 = row.Field<string>("AddressLine1"),
                        AddressLine2 = row.Field<string>("AddressLine2"),
                        City = row.Field<string>("City"),
                        State = row.Field<string>("State"),
                        PinCode = row.Field<string>("PinCode"),
                        MobileNumber = row.Field<string>("MobileNumber"),
                    });
                });
            }
            if (lstAddress != null && lstAddress.Count > 0)
            {
                var address = lstAddress.FirstOrDefault();

                lblFullName.Text = address.FullName;
                lblAddressLine1.Text = address.AddressLine1;
                lblAddressLine2.Text = address.AddressLine2;
                lblCityStatePin.Text = $"{address.City}, {address.State} - {address.PinCode}";
                lblMobile.Text = address.MobileNumber;
            }

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                ds.Tables[0].AsEnumerable().ToList().ForEach(row =>
                {
                    lstCartProducts.Add(new Product
                    {
                        ProductKey = row.Field<int>("ProductKey"),
                        CartItemKey = row.Field<int>("CartItemKey"),
                        ProductName = row.Field<string>("ProductName"),
                        Price = row.Field<decimal>("Price"),
                        ImageURl = row.Field<string>("ImageURl"),
                        DiscountedPrice = row.Field<decimal>("DiscountedPrice"),
                        Quantity = row.Field<int>("Quantity"),
                        CreatedOn = row.Field<DateTime>("AddedCartFrom")
                    });
                });


                // Save Product Keys
                lstCartItemKey = lstCartProducts.Select(x => x.CartItemKey).ToList();
                ViewState["CartItemKey"] = lstCartItemKey;

                rptCartProducts.DataSource = lstCartProducts;
                rptCartProducts.DataBind();


                decimal totalMRPPrice = lstCartProducts.Sum(x => x.Price);
                decimal totalDiscountedPrice = lstCartProducts.Sum(x => x.DiscountedPrice);
                decimal savedAmount = totalDiscountedPrice;
                int platformFee = 7;
                int handlingFee = 9;


                // Bind to labels (Formatted)
                lblTotalMRP.Text = totalMRPPrice.ToString("N2");
                lblDiscount.Text = totalDiscountedPrice.ToString("N2");
                lblTotalAmount.Text = ((totalMRPPrice - totalDiscountedPrice) + platformFee + handlingFee).ToString("N2");
                lblSavedAmount.Text = savedAmount.ToString("N2");
                lblPlatformFee.Text = platformFee.ToString("N2");
                lblHandlingFee.Text = handlingFee.ToString("N2");

            }
            else
            {
                rptCartProducts.DataSource = null;
                rptCartProducts.DataBind();

            }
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
        protected void btnContinue_Click(object sender, EventArgs e)
        {

            List<int> lstCartItemKey = ViewState["CartItemKey"] as List<int>;

            if (lstCartItemKey != null)
            {
                var data = lstCartItemKey;
                int[] arr = data.ToArray();
                string cartItemKeys = string.Join(",", arr);


                // Redirect to the checkout page
                lblTotalMRP.Text = lblTotalMRP.Text.Replace("₹", "").Trim();
                lblTotalAmount.Text = lblTotalAmount.Text.Replace("₹", "").Trim();
                lblPlatformFee.Text = lblPlatformFee.Text.Replace("₹", "").Trim();
                lblHandlingFee.Text = lblHandlingFee.Text.Replace("₹", "").Trim();

                int retVal = ManageProductDetails.PlaceOrderForCheckOut(username, Convert.ToDecimal(lblTotalMRP.Text), Convert.ToDecimal(lblTotalAmount.Text), Convert.ToDecimal(lblPlatformFee.Text), Convert.ToDecimal(lblHandlingFee.Text), cartItemKeys);
                if (retVal == 1)
                {
                    // Redirect to the checkout page
                    Response.Redirect("Payment.aspx");
                }
            }





        }
    }
}