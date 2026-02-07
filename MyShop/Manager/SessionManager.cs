using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace MyShop.Manager
{
    public class SessionManager
    {
        private const string SessionGuidKey = "SessionGUID";
        private const string UsernameKey = "Username";

        public static string SessionGUID
        {
            get
            {
                if (HttpContext.Current.Session[SessionGuidKey] != null)
                    return HttpContext.Current.Session[SessionGuidKey].ToString();
                return null;
            }
            set
            {
                HttpContext.Current.Session[SessionGuidKey] = value;
            }
        }

        public static string Username
        {
            get
            {
                if (HttpContext.Current.Session[UsernameKey] != null)
                    return HttpContext.Current.Session[UsernameKey].ToString();
                return null;
            }
            set
            {
                HttpContext.Current.Session[UsernameKey] = value;
            }
        }
        public static string UserRole
        {
            get { return (string)HttpContext.Current.Session["UserRole"]; }
            set { HttpContext.Current.Session["UserRole"] = value; }
        }

        public static bool IsLoggedIn
        {
            get { return !string.IsNullOrEmpty(SessionGUID); }
        }

        // Alternative expression-bodied property
        //public static bool IsLoggedIn => !string.IsNullOrEmpty(SessionGUID);

        public static void ClearSession()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }


        //// 🔹 Common page access handler
        //public static void HandlePageAccess(Page page)
        //{
        //    if (!IsLoggedIn)
        //    {
        //        page.Response.Redirect("Login.aspx");
        //        return;
        //    }

        //    string role = UserRole;
        //    string currentPage = page.Request.Url.Segments.Last().ToLower();

        //    // 🔸 Admin-only pages
        //    if (role == "User" && currentPage == "index.aspx")
        //    {
        //        page.Response.Redirect("UserIndex.aspx");
        //    }

        //    // 🔸 User-only pages
        //    if (role == "Admin" && currentPage == "userindex.aspx")
        //    {
        //        page.Response.Redirect("Index.aspx");
        //    }
        //}
    }
}