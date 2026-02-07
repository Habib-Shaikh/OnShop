using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages.AdminPages
{
    public partial class ManageProducts : System.Web.UI.Page
    {
         #region "Declaration"
        public string username = string.Empty;
        public decimal lkpddlSelectedProductkey;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path).ToLower();
            username = SessionManager.Username;
            AuthManager.EnsureRole("Admin");

            if (!IsPostBack)
            {
                BindProducts(txtSearch.Text.Trim());
                //BindProducts();
                // Admin product logic
            }
        }
        protected void btnManageProduct_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateProduct.aspx");
        }

        //private void BindProducts()
        //{
        //    List<Product> lstProducts = ManageProductDetails.GetAllProducts();

        //    gvProducts.DataSource = lstProducts;
        //    gvProducts.DataBind();
        //}
        private void BindProducts(string searchText = "")
        {
            List<Product> lstProducts = ManageProductDetails.GetAllProducts();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                lstProducts = lstProducts
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.ProductName) &&
                         p.ProductName.ToLower().Contains(searchText)) ||
                        (!string.IsNullOrEmpty(p.Brand) &&
                         p.Brand.ToLower().Contains(searchText))
                    )
                    .ToList();
            }

            gvProducts.DataSource = lstProducts;
            gvProducts.DataBind();
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindProducts();
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindProducts(txtSearch.Text.Trim());
        }

 

        [WebMethod]
        public static bool DeleteProduct(int productKey )
        {
            try
            {
                string username = HttpContext.Current.Session["Username"]?.ToString();

                if (string.IsNullOrEmpty(username))
                    return false;
                return ManageProductDetails.DeleteProduct(productKey, username);
            }
            catch
            {
                return false;
            }
        }
    }
}