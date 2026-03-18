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
    public partial class Payment : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        ProductOrder objProductOrder = new ProductOrder();

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            username = SessionManager.Username;

            if (!IsPostBack)
            {


                BindOrderSummary();
            }
        }

        private void BindOrderSummary()
        {

            objProductOrder = ManageOrderDetails.OrderSummary(username);

            lblMRP.Text = objProductOrder.TotalMRPAmount.ToString();
            lblPlatformFee.Text = objProductOrder.PlatFormFee.ToString();
            lblHandlingFee.Text = objProductOrder.HandlingFee.ToString();
            lblDiscount.Text = objProductOrder.DiscountedAmount.ToString();
            lblTotalAmount.Text = objProductOrder.TotalAmount.ToString();

            hdfOrderKey.Value = objProductOrder.OrderKey.ToString();
            hdfCartItemKeys.Value = objProductOrder.CartItemKeys.ToString();

        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {



            int orderKey = Convert.ToInt32(hdfOrderKey.Value);
            string cartItemKeys = hdfCartItemKeys.Value;
            int retVal = ManageProductDetails.PlaceOrder(username, orderKey, cartItemKeys);
            if (retVal == 2)
            {
                Response.Redirect("PlacedOrder.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "Something Went Wrong ", true);

            }

        }
    }
}