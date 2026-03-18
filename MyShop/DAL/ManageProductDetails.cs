using MyShop.Models;
using MyShop.pages.AdminPages;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MyShop.DAL
{
    public class ManageProductDetails
    {
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;

        public ManageProductDetails() { }

        public static int CreateProduct(Product objProduct, string username)
        {
            int retVal = 0;
            SqlConnection con = new SqlConnection(_dbConnection);
            con.Open();

            SqlTransaction tran = con.BeginTransaction();

            try
            {
                SqlCommand cmd = new SqlCommand("USP_CREATE_PRODUCT", con, tran);
                cmd.CommandType = CommandType.StoredProcedure;

                // Input parameters
                cmd.Parameters.AddWithValue("@ProductName", objProduct.ProductName);
                cmd.Parameters.AddWithValue("@ProductCategorykey", objProduct.ProductCategorykey);
                cmd.Parameters.AddWithValue("@Brand", (object)objProduct.Brand ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", objProduct.Price);
                cmd.Parameters.AddWithValue("@DiscountedPrice", (object)objProduct.DiscountedPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ImageURl", objProduct.ImageURl);
                cmd.Parameters.AddWithValue("@ProductDescription", (object)objProduct.ProductDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Username", username);

                // Output parameter
                SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                cmd.ExecuteNonQuery();

                retVal = Convert.ToInt32(outputParam.Value);

                if (retVal == 1)
                {
                    // ✅ SUCCESS → COMMIT
                    tran.Commit();
                }

            }
            catch (Exception)
            {
                // ❌ ERROR → ROLLBACK
                tran.Rollback();
                retVal = 0;
                throw; // optional
            }
            finally
            {
                con.Close();
            }

            return retVal;
        }
        public static List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();



            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_PRODUCT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ACTION", "FETCH_ALL");

                SqlParameter outParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        products.Add(new Product
                        {
                            ProductKey = Convert.ToInt32(dr["PRD_KEY"]),
                            ProductName = dr["PRD_NAME"].ToString(),
                            Brand = dr["PRD_BRAND"].ToString(),
                            Price = Convert.ToDecimal(dr["PRD_PRICE"]),
                            DiscountedPrice = Convert.ToDecimal(dr["PRD_DISCOUNT_PRICE"]),
                            ImageURl = dr["PRD_IMAGE_URL"].ToString(),
                            ProductDescription = dr["PRD_DESCRIPTION"].ToString()
                        });
                    }
                }
            }

            return products;
        }


        public static bool DeleteProduct(int productKey, string username)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                using (SqlCommand cmd = new SqlCommand("USP_MANAGE_PRODUCT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ACTION", "DELETE");
                    cmd.Parameters.AddWithValue("@PRODUCT_KEY", productKey);
                    cmd.Parameters.AddWithValue("@Username", username);

                    SqlParameter outParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outParam.Value) == 1;
                }
            }
            catch (Exception ex)
            {
                // 🔴 log this exception (important)
                // Logger.Log(ex);
                return false;
            }
        }

        public static List<Product> FetchProductByKey(int productKey)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_PRODUCT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ACTION", "FETCH_BY_KEY");
                cmd.Parameters.AddWithValue("@PRODUCT_KEY", productKey);
                SqlParameter outParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Product obj = new Product
                        {
                            ProductKey = Convert.ToInt32(dr["PRD_KEY"]),
                            ProductName = dr["PRD_NAME"].ToString(),
                            ProductCategorykey = Convert.ToInt32(dr["PRD_LKP_CATEGORY_KEY"]),
                            Brand = dr["PRD_BRAND"].ToString(),
                            Price = Convert.ToDecimal(dr["PRD_PRICE"]),
                            DiscountedPrice = Convert.ToDecimal(dr["PRD_DISCOUNT_PRICE"]),
                            ImageURl = dr["PRD_IMAGE_URL"].ToString(),
                            ProductDescription = dr["PRD_DESCRIPTION"].ToString()
                        };

                        products.Add(obj);
                    }
                }
            }

            return products;
        }

        public static int UpdateProduct(Product obj, string username)
        {
            int retVal = 0;
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_PRODUCT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ACTION", "UPDATE");
                cmd.Parameters.AddWithValue("@PRODUCT_KEY", obj.ProductKey);
                cmd.Parameters.AddWithValue("@ProductName", obj.ProductName);
                cmd.Parameters.AddWithValue("@ProductCategorykey", obj.ProductCategorykey);
                cmd.Parameters.AddWithValue("@Brand", obj.Brand);
                cmd.Parameters.AddWithValue("@Price", obj.Price);
                cmd.Parameters.AddWithValue("@DiscountedPrice", obj.DiscountedPrice);
                //cmd.Parameters.AddWithValue("@ImageURl", obj.ImageURl);
                cmd.Parameters.AddWithValue("@ProductDescription", obj.ProductDescription);
                cmd.Parameters.AddWithValue("@Username", username);

                SqlParameter outParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                outParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outParam);

                con.Open();
                cmd.ExecuteNonQuery();

                retVal = Convert.ToInt32(cmd.Parameters["@RET_VAL"].Value);
            }

            return retVal;
        }

        public static List<Product> FetchProducts(Product objProduct)
        {
            List<Product> lstProducts = new List<Product>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_PRODUCTS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Product product = new Product
                            {
                                ProductKey = Convert.ToInt32(dr["ProductKey"]),
                                ProductName = dr["ProductName"].ToString(),
                                Price = Convert.ToDecimal(dr["Price"]),
                                ImageURl = dr["ImageURl"].ToString()
                            };

                            lstProducts.Add(product);
                        }
                    }
                }
            }

            return lstProducts;
        }
        public static DataTable LoadProductDetails(int productKey)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_SINGLE_PRODUCT_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parameter
                    cmd.Parameters.AddWithValue("@ProductKey", productKey);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public static int ProductAddToCartDb(Product selectedProduct, string username)
        {
            int retVal = 0;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_INSERT_PRODUCT_ADD_TO_CART", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProductKey", selectedProduct.ProductKey);
                cmd.Parameters.AddWithValue("@Username", username);

                var retParam = cmd.Parameters.Add("@RET_VAL", SqlDbType.Int);
                retParam.Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();

                retVal = Convert.ToInt32(retParam.Value);
            }

            return retVal;
        }


        public static DataSet FetchProductAddToCartDb(Product objProduct, string username)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("USP_FETCH_PRODUCT_ADD_TO_CART", con))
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

        public static int DeleteProductFromCart(int productKey, string username)
        {
            int retVal = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                using (SqlCommand cmd = new SqlCommand("USP_DELETE_PRODUCT_FROM_CART", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProductKey", productKey);
                    cmd.Parameters.AddWithValue("@Username", username);

                    var retParam = cmd.Parameters.Add("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    retVal = Convert.ToInt32(retParam.Value);
                }
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                retVal = 0;
            }

            return retVal;
        }

        public static bool IsWishListedProduct(int productKey, string username)
        {
            if (string.IsNullOrEmpty(username))
                return false;

            bool result = false;

            try
            {
                using (SqlConnection con = new SqlConnection(_dbConnection))
                using (SqlCommand cmd = new SqlCommand("USP_MANAGE_WISHLIST", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ACTION", "CHECK");
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PRD_KEY", productKey);

                    SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Bit);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    result = Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                result = false;
            }

            return result;
        }

        public static void RemoveWishlistProduct(int productKey, string username)
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_WISHLIST", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ACTION", "REMOVE");
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PRD_KEY", productKey);
                cmd.Parameters.Add("@RET_VAL", SqlDbType.Bit).Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
            }

        }
        public static void InsertWishlistProduct(int productKey, string username)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_WISHLIST", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ACTION", "ADD");
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PRD_KEY", productKey);
                //cmd.Parameters.Add("@RET_VAL", SqlDbType.Bit).Direction = ParameterDirection.Output;

                SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Bit);
                outputParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outputParam);

                con.Open();
                cmd.ExecuteNonQuery();

                result = Convert.ToBoolean(outputParam.Value);
            }

        }

        public static List<Product> GetWishlist(string username)
        {
            List<Product> list = new List<Product>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_FETCH_USER_WISHLIST", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product item = new Product
                        {
                            ProductKey = Convert.ToInt32(reader["ProductKey"]),
                            WishListKey = Convert.ToInt32(reader["WishListKey"]),
                            ImageURl = reader["ImageURL"]?.ToString(),
                            ProductName = reader["ProductName"]?.ToString(),
                            Brand = reader["Brand"]?.ToString(),
                            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                            CreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn"))
                        };

                        list.Add(item);
                    }
                }
            }

            return list;
        }

        public static bool DeleteWishlist(string username, int productId)
        {
            bool result = false;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_DELETE_WISHLIST_ITEM", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@ProductId", productId);

                SqlParameter output = new SqlParameter("@RET_VAL", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(output);

                con.Open();
                cmd.ExecuteNonQuery();

                result = Convert.ToBoolean(output.Value);
            }

            return result;
        }

        public static void UpdateCartQuantity(int productKey, string username, int quantity)
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_UPDATE_CART_QUANTITY", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@ProductKey", productKey);

                cmd.Parameters.AddWithValue("@Quantity", quantity);
                //SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                //outputParam.Direction = ParameterDirection.Output;
                //cmd.Parameters.Add(outputParam);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static int PlaceOrderForCheckOut(string username, decimal totalMRPPrice, decimal totalOrderPrice, decimal platformFee, decimal handlingFee, string cartItemKeys)
        {
            int retValue = 0;
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_ORDERS", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@TotalMRPPrice", totalMRPPrice);
                cmd.Parameters.AddWithValue("@TotalPrice", totalOrderPrice);
                cmd.Parameters.AddWithValue("@PlatFormFee", platformFee);
                cmd.Parameters.AddWithValue("@HandlingFee", handlingFee);
                cmd.Parameters.AddWithValue("@CartItemKeys", cartItemKeys);

                cmd.Parameters.AddWithValue("@Action", "CHECKOUT");
                SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);
                con.Open();
                cmd.ExecuteNonQuery();
                retValue = Convert.ToInt32(outputParam.Value);
                if (retValue == 1) {
                    return retValue;

                }
                return -1; ;
            }
      
        }

        public static int PlaceOrder(string username ,int orderKey, string cartItemKeys)
        {
            int retValue = 0;
            using (SqlConnection con = new SqlConnection(_dbConnection))
            using (SqlCommand cmd = new SqlCommand("USP_MANAGE_ORDERS", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@OrderKey", orderKey);
                cmd.Parameters.AddWithValue("@CartItemKeys", cartItemKeys);

                cmd.Parameters.AddWithValue("@Action", "PLACE");
                SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);
                con.Open();
                cmd.ExecuteNonQuery();
                retValue = Convert.ToInt32(outputParam.Value);
                if (retValue == 2)
                {
                    return retValue;

                }
                return -1; ;
            }

        }
    }
}