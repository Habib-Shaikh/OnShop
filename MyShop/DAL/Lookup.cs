using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MyShop.DAL
{
    public class Lookup
    {
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;

        public static DataTable GetProductCategories(string lookupCode)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(_dbConnection);
            SqlCommand cmd = new SqlCommand("USP_FETCH_PROCDUCT_CATEGORIES", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LKP_CODE", lookupCode);

            try
            {
                connection.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                throw; 
                // optional – log here if needed
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }



    }
}