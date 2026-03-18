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
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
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

        protected void btnView_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int orderKey = Convert.ToInt32(btn.CommandArgument);

            //Response.Redirect("OrderDetails.aspx?OrderKey=" + orderKey);
        }
    }
}