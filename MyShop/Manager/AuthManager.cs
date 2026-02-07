using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyShop.Manager
{
    public static class AuthManager
    {
        public static void EnsureLoggedIn()
        {
            if (!SessionManager.IsLoggedIn)
            {
                HttpContext.Current.Response.Redirect("Login.aspx");
            }
        }

        public static void EnsureRole(string role)
        {
            if (!SessionManager.IsLoggedIn ||
                !string.Equals(SessionManager.UserRole, role, StringComparison.OrdinalIgnoreCase))
            {
                HttpContext.Current.Response.Redirect("Unauthorized.aspx");
            }
        }
    }

}