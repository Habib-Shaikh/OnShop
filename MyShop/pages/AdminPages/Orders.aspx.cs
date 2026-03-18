using MyShop.DAL;
using MyShop.Manager;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages.AdminPages
{
    public partial class Orders : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            username = SessionManager.Username;
            if (!IsPostBack)
            {


                BindCategoryDropdown();

                LoadOrders();
            }



        }

        DataTable dtOrders;

        private void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_ORDERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", Session["Username"].ToString());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    dtOrders = new DataTable();
                    da.Fill(dtOrders);

                    ViewState["Orders"] = dtOrders;

                    DataView dv = new DataView(dtOrders);

                    DataTable distinctOrders =
                        dv.ToTable(true, "OrderKey", "TrackingNumber", "PlacedOn", "Status", "Username");

                    rptOrders.DataSource = distinctOrders;
                    rptOrders.DataBind();
                }
            }
        }

        protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;

                int orderKey = Convert.ToInt32(row["OrderKey"]);

                DataTable dt = (DataTable)ViewState["Orders"];

                DataView dv = new DataView(dt);
                dv.RowFilter = "OrderKey=" + orderKey;

                Repeater rptProducts =
                    (Repeater)e.Item.FindControl("rptProducts");

                rptProducts.DataSource = dv;
                rptProducts.DataBind();
            }
        }
        private void BindCategoryDropdown()
        {
            string lookupCode = "Status";

            DataTable dtCategories = Lookup.GetProductCategories(lookupCode);

            if (dtCategories != null && dtCategories.Rows.Count > 0)
            {
                ddlStatus.DataSource = dtCategories;
                ddlStatus.DataTextField = "LKP_DESC";   // Display text
                ddlStatus.DataValueField = "LKP_KEY";   // Value (key)

                ddlStatus.DataBind();
            }

            ddlStatus.Items.Insert(0, new ListItem("-- Select Status --", ""));
        }
        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hdnOrderKey.Value))
                return;

            int orderKey = Convert.ToInt32(hdnOrderKey.Value);
            int statusKey =  Convert.ToInt32(ddlStatus.SelectedValue);
            string notes = txtNotes.Text ?? string.Empty;

            if (string.IsNullOrEmpty((statusKey).ToString()))
            {
                // Optionally show validation message
                return;
            }




            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_UPDATE_ORDER_STATUS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OrderKey", orderKey);
                    cmd.Parameters.AddWithValue("@StatusKey", statusKey);
                    cmd.Parameters.AddWithValue("@Username", username);

                    // ✅ OUTPUT parameter
                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // ✅ Get return value
                    int result = Convert.ToInt32(retParam.Value);

                    // ✅ Handle result
                    if (result == 1)
                    {
                        // Close modal using JavaScript
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", 
                            "var modal = bootstrap.Modal.getInstance(document.getElementById('updateStatusModal')); if(modal) { modal.hide(); } alert('Order status updated successfully!');", true);
                    }
                    else
                    {
                        // Show error alert
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorAlert", 
                            "alert('Something went wrong. Please try again.');", true);
                    }
                }
            }

            // Reload orders after update
            LoadOrders();
        }
    }
}