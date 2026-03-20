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
    public partial class Dashboard : System.Web.UI.Page
    {
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();
                //LoadNotifications();
            }
        }

        private void LoadDashboardData()
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_GET_DASHBOARD_DATA", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblTotalOrders.Text = dr["TotalOrders"].ToString();
                    lblCartOrders.Text = dr["CartOrders"].ToString();
                    lblWishlistOrders.Text = dr["WishlistOrders"].ToString();
                    lblTotalUsers.Text = dr["TotalUsers"].ToString();
                }
            }
        }

        private void LoadNotifications()
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_GET_NOTIFICATIONS", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                rptNotifications.DataSource = dr;
                rptNotifications.DataBind();
            }
        }
    }
}