using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MyShop.DAL
{
    public class ManageOrderDetails
    {
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
        public static ProductOrder OrderSummary(string Username)
        {
            ProductOrder objProductOrder= new ProductOrder();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_GET_LATEST_ORDERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", Username);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        objProductOrder.OrderKey = Convert.ToInt32(dr["ORD_KEY"]);
                        objProductOrder.TotalMRPAmount = Convert.ToDecimal(dr["ORD_MRP_AMOUNT"]);
                        objProductOrder.TotalAmount = Convert.ToDecimal(dr["ORD_TOTAL_AMOUNT"]);
                        objProductOrder.PlatFormFee = Convert.ToDecimal(dr["ORD_PLATFORM_FEE"]);
                        objProductOrder.HandlingFee = Convert.ToDecimal(dr["ORD_HANDLING_FEE"]);
                        objProductOrder.DiscountedAmount = Convert.ToDecimal(dr["ORD_DISCOUNTED_AMT"]);
                        objProductOrder.CartItemKeys = dr["ORD_Cart_ItemKeys"].ToString();

                        //decimal total =
                        //    Convert.ToDecimal(dr["ORD_TOTAL_AMOUNT"])
                        //    + Convert.ToDecimal(dr["ORD_PLATFORM_FEE"])
                        //    + Convert.ToDecimal(dr["ORD_HANDLING_FEE"])
                        //    - Convert.ToDecimal(dr["ORD_DISCOUNTED_AMT"]);

                        //lblTotalAmount.Text = total.ToString("N2");
                    }
                }
            }
            return objProductOrder;
        }


        public static DataSet FetchOrderData(string username)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("USP_FETCH_ORDERS", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(ds);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
    }
}