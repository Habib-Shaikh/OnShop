using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (SessionManager.IsLoggedIn)
            {
                Response.Redirect("Index.aspx");
                return;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                User objUser = new User();
                fnAssignValuesToObject(objUser);
                if (fnValidate())
                {
                    int retValue = ManageUserDetails.CheckUserCredientials(objUser);
                    if (retValue == 1)
                    {
                        string role = ManageUserDetails.CheckUserRole(objUser);

                        if (!string.IsNullOrEmpty(role))
                        {
                            SessionManager.SessionGUID = Guid.NewGuid().ToString();
                            SessionManager.Username = txtUsername.Text.Trim();
                            SessionManager.UserRole = role;  // 🔹 Store the role in session
                            Session["IsLoggedIn"] = true;
                         
                            // 🔹 Single redirect only
                            Response.Redirect("Index.aspx");

                        }
                    }
                    else
                    {
                        lblMessage.Text = "Invalid credentials!";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

            }

        }

        private bool fnValidate()
        {
            //some validation logic for input fields
            return true;

        }

        public void fnAssignValuesToObject(User objUser)
        {
            objUser.Username = txtUsername.Text.Trim();
            objUser.Password = txtPassword.Text.Trim();


        }
        ////
        ///


        /// Store OTP in session
        private const string SessionOTPKey = "OTPCode";
        private const string SessionEmailKey = "UserEmail";

        #region "SendOTP"
        [WebMethod(EnableSession = true)]
        public static string SendOTP(string email)
        {
            if (string.IsNullOrEmpty(email))
                return "Please enter your email.";

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
                return "Please enter a valid email address.";

            // ✅ Check if email exists in your DB
            bool exists = ManageUserDetails.IsEmailMapWithUser(email); 
            if (!exists)

                return "Email not found in our records.";

            // ✅ Generate OTP
            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();

            // ✅ Save OTP + Email in Session
            HttpContext.Current.Session[SessionOTPKey] = otp;
            HttpContext.Current.Session[SessionEmailKey] = email;

            // ✅ Send email
            sendEmail(email, otp);
            return "OTP sent to your email";
        }
        #endregion

        #region "VerifyOTP"

        [WebMethod(EnableSession = true)]
        public static string VerifyOTP(string otp)
        {
            if (HttpContext.Current.Session[SessionOTPKey] == null)
                return "OTP expired. Please request again.";

            string savedOtp = HttpContext.Current.Session[SessionOTPKey].ToString();
            if (otp != savedOtp)
                return "Invalid OTP.";

            return "OK"; // client checks this
        }

        #endregion

        #region "ResetPassword"
        [WebMethod(EnableSession = true)]
        public static string ResetPassword(string newPwd, string confirmPwd)
        {
            if (string.IsNullOrEmpty(newPwd) || string.IsNullOrEmpty(confirmPwd))
                return "Please fill both password fields.";

            if (newPwd != confirmPwd)
                return "Passwords do not match.";

            string email = HttpContext.Current.Session[SessionEmailKey] as string;
            if (string.IsNullOrEmpty(email))
                return "Session expired. Please start again.";

            // ✅ Update password in DB for this email
            int updated = ManageUserDetails.UpdatePassword(email, newPwd);
            if (updated == 1)
            {
                return "Password successfully reset!";
            }
            else
            {
                return "Error resetting password. Try again.";
            }
        }
        #endregion

        #region "sendEmail"
        public static void sendEmail(string email, string otp)
        {
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress("nadeemmi313@gmail.com");
                    mail.To.Add(email);
                    mail.Subject = "OTP Verification";
                    mail.Body = $"Your OTP is: {otp}";

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential("nadeemmi313@gmail.com", "cajhhydvzgwngots"); // App password

                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }

        #endregion
    }
}