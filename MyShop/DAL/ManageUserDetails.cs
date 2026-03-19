using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace MyShop.DAL
{
    public class ManageUserDetails
    {
        private static readonly string _dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;

        public ManageUserDetails(string dbConnection)
        {
            //dbConnection = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
            //_dbConnection = dbConnection;
        }

        public static int RegisterUserDetails(User objUser)
        {
            int retVal = 0;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_USER_REGISTRATION", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.AddWithValue("@Username", objUser.Username);
                    cmd.Parameters.AddWithValue("@EmailId", string.IsNullOrEmpty(objUser.EmailId) ? (object)DBNull.Value : objUser.EmailId);
                    cmd.Parameters.AddWithValue("@Password", objUser.Password);

                    // Output parameter
                    SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // Read output value
                    retVal = Convert.ToInt32(outputParam.Value);
                }
            }

            return retVal;
        }

        public static int CheckUserCredientials(User objUser)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_CHECK_USER_CREDIENTIALS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.AddWithValue("@Username", objUser.Username);
                    cmd.Parameters.AddWithValue("@Password", objUser.Password);

                    // Output parameter
                    SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    result = Convert.ToInt32(outputParam.Value);
                }
            }

            return result; // 1 = success, 0 = fail
        }

        public static string CheckUserRole(User objUser)
        {
            string roleName = null;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_CHECK_USER_ROLE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.AddWithValue("@Username", objUser.Username);
                    cmd.Parameters.AddWithValue("@Password", objUser.Password);

                    // Output parameter
                    SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.NVarChar, 100)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (outputParam.Value != DBNull.Value)
                        roleName = outputParam.Value.ToString();
                }
            }

            return roleName; // role name OR null
        }

        public static bool IsEmailMapWithUser(string email)
        {
            bool isExist = false;
            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_CHECK_EMAIL_EXIST", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    cmd.Parameters.AddWithValue("@Email", email);

                    // Output parameter
                    SqlParameter outputParam = new SqlParameter("@IsExist", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    isExist = Convert.ToBoolean(outputParam.Value);
                }
            }

            return isExist; // true = email exists, false = not exists
        }

        public static int UpdatePassword(string email, string newPassword)
        {
            int result = -1;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    using (SqlCommand cmd = new SqlCommand("USP_UPDATE_PASSWORD", con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Input parameters
                        cmd.Parameters.AddWithValue("@Email", email.Trim());
                        cmd.Parameters.AddWithValue("@NewPassword", newPassword);

                        // Output parameter
                        SqlParameter outputParam = new SqlParameter("@RET_VAL", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);

                        cmd.ExecuteNonQuery();

                        result = Convert.ToInt32(outputParam.Value);

                        // ✅ Commit transaction
                        transaction.Commit();
                    }
                }
                catch (Exception)
                {
                    // ❌ Rollback transaction
                    transaction.Rollback();
                    result = -1;

                    // Optional: log exception
                    // Logger.Log(ex);
                }
            }

            return result;
        }

        public static List<User> FetchUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_MANAGE_USERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // NEW CHANGES
                    cmd.Parameters.AddWithValue("@Action", "Fetch");

                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            users.Add(new User
                            {
                                Userkey = Convert.ToInt32(dr["UserKey"]),
                                Username = dr["Username"].ToString(),
                                FullName = dr["FullName"].ToString(),
                                EmailId = dr["EmailId"].ToString(),
                                ContactNo = dr["ContactNo"].ToString(),
                                CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),

                                UpdatedDate = dr["UpdatedDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["UpdatedDate"]),

                                LastAccessedOn = dr["LastAccessedOn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["LastAccessedOn"]),

                                IsActive = Convert.ToBoolean(dr["IsActive"]),
                                IsLocked = Convert.ToBoolean(dr["IsLocked"]),
                                FailedLoginAttempts = Convert.ToInt32(dr["FailedLoginAttempts"]),
                                IsVisible = Convert.ToBoolean(dr["IsVisible"]),
                                IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                            });
                        }
                    }

                    // Optional: Read Return Value
                    int retVal = retParam.Value != DBNull.Value ? Convert.ToInt32(retParam.Value) : 0;
                }
            }

            return users;
        }


        public static User LoadUser(int userId)
        {
            User user = null;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_MANAGE_USERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // NEW CHANGES
                    cmd.Parameters.AddWithValue("@UserKey", userId);
                    cmd.Parameters.AddWithValue("@Action", "FetchById");

                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = new User
                            {
                                Userkey = Convert.ToInt32(dr["UserKey"]),
                                Username = dr["Username"].ToString(),
                                FullName = dr["FullName"].ToString(),
                                EmailId = dr["EmailId"].ToString(),
                                ContactNo = dr["ContactNo"].ToString(),

                                IsActive = Convert.ToBoolean(dr["IsActive"]),
                                IsLocked = Convert.ToBoolean(dr["IsLocked"]),
                                IsVisible = Convert.ToBoolean(dr["IsVisible"]),
                                IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                            };
                        }
                    }

                    // Optional: Read Return Value
                    int retVal = retParam.Value != DBNull.Value ? Convert.ToInt32(retParam.Value) : 0;

                }
            }

            return user;
        }

        public static int UpdateUser(User objUser)
        {
            int retVal = 0;

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_MANAGE_USERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserKey", objUser.Userkey);
                    cmd.Parameters.AddWithValue("@IsActive", objUser.IsActive);
                    cmd.Parameters.AddWithValue("@IsLocked", objUser.IsLocked);
                    cmd.Parameters.AddWithValue("@IsVisible", objUser.IsVisible);
                    cmd.Parameters.AddWithValue("@IsDeleted", objUser.IsDeleted);
                    cmd.Parameters.AddWithValue("@Action", "Update");

                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    retVal = retParam.Value != DBNull.Value ? Convert.ToInt32(retParam.Value) : 0;
                }
            }

            return retVal;
        }


        public static List<Profile> GetUserProfile(string username)
        {
            List<Profile> list = new List<Profile>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_USER_PROFILE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Profile profile = new Profile
                            {
                                UserKey = Convert.ToInt32(dr["UserKey"]),
                                Username = dr["Username"].ToString(),
                                EmailId = dr["EmailId"].ToString(),

                                FirstName = dr["FirstName"].ToString(),
                                MiddleName = dr["MiddleName"].ToString(),
                                LastName = dr["LastName"].ToString(),
                                ContactNo = dr["ContactNo"].ToString(),
                                UserImage = dr["UserImage"].ToString(),

                                LocationKey = dr["LocationKey"] == DBNull.Value
                                                ? (int?)null
                                                : Convert.ToInt32(dr["LocationKey"]),

                                Address1 = dr["Address1"].ToString(),
                                Address2 = dr["Address2"].ToString(),
                                City = dr["City"].ToString(),
                                State = dr["State"].ToString(),
                                Pincode = dr["Pincode"].ToString(),
                                Country = dr["Country"].ToString()
                            };

                            list.Add(profile);
                        }
                    }
                }
            }

            return list;
        }

        public static List<Profile> GetUserDetails(int userKey)
        {
            List<Profile> list = new List<Profile>();

            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_FETCH_USER_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserKey", userKey);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Profile profile = new Profile
                            {
                                UserKey = Convert.ToInt32(dr["UserKey"]),
                                Username = dr["Username"].ToString(),
                                EmailId = dr["EmailId"].ToString(),

                                FirstName = dr["FirstName"].ToString(),
                                MiddleName = dr["MiddleName"].ToString(),
                                LastName = dr["LastName"].ToString(),
                                ContactNo = dr["ContactNo"].ToString(),
                                UserImage = dr["UserImage"].ToString(),

                                LocationKey = dr["LocationKey"] == DBNull.Value
                                                ? (int?)null
                                                : Convert.ToInt32(dr["LocationKey"]),

                                Address1 = dr["Address1"].ToString(),
                                Address2 = dr["Address2"].ToString(),
                                City = dr["City"].ToString(),
                                State = dr["State"].ToString(),
                                Pincode = dr["Pincode"].ToString(),
                                Country = dr["Country"].ToString()
                            };

                            list.Add(profile);
                        }
                    }
                }
            }

            return list;
        }

        public static int UpdateUserData(Models.Profile objProfile)
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_UPDATE_USER_PROFILE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", objProfile.Username);
                    cmd.Parameters.AddWithValue("@FirstName", objProfile.FirstName);
                    cmd.Parameters.AddWithValue("@MiddleName", objProfile.MiddleName);
                    cmd.Parameters.AddWithValue("@LastName", objProfile.LastName);
                    cmd.Parameters.AddWithValue("@Contact", objProfile.ContactNo);
                    cmd.Parameters.AddWithValue("@UserImage", (object)objProfile.UserImage ?? DBNull.Value);

                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);


                    con.Open();

                    cmd.ExecuteNonQuery();

                    int result = Convert.ToInt32(retParam.Value);
                    return result;
                }
            }
        }

        public static int SaveUserLocation(Models.Profile objProfile)
        {
            using (SqlConnection con = new SqlConnection(_dbConnection))
            {
                using (SqlCommand cmd = new SqlCommand("USP_SAVE_USER_LOCATION", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", objProfile.Username);
                    cmd.Parameters.AddWithValue("@Address1", objProfile.Address1);
                    cmd.Parameters.AddWithValue("@Address2", objProfile.Address2);
                    cmd.Parameters.AddWithValue("@City", objProfile.City);
                    cmd.Parameters.AddWithValue("@State", objProfile.State);
                    cmd.Parameters.AddWithValue("@Pincode", objProfile.Pincode);
                    cmd.Parameters.AddWithValue("@Country", objProfile.Country);
                    SqlParameter retParam = new SqlParameter("@RET_VAL", SqlDbType.Int);
                    retParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(retParam);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    int result = Convert.ToInt32(retParam.Value);
                    return result;
                }
            }
        }
    }
}