using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages.AdminPages
{
    public partial class EditProduct : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        public decimal lkpddlSelectedProductkey;
        int productKey;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path).ToLower();
            username = SessionManager.Username;
    
            if (!IsPostBack)
            {
                
                if (int.TryParse(Request.QueryString["id"], out productKey))
                {
                    ViewState["ProductKey"] = productKey;
                    BindCategoryDropdown();
                    fetchProductByKey(productKey);
                }
                else
                {
                    Response.Redirect("ManageProducts.aspx");
                }
            }
        }

        public void fetchProductByKey(int productKey) {

            List<Product> list = ManageProductDetails.FetchProductByKey(productKey);

            if (list.Count > 0)
            {
                Product p = list[0];

                txtProductName.Text = p.ProductName;
                ddlCategory.SelectedValue = p.ProductCategorykey.ToString();
                txtBrand.Text = p.Brand;
                txtProductPrice.Text = p.Price.ToString();
                txtDiscountedPrice.Text = p.DiscountedPrice.ToString();
                // ✅ STORE IMAGE URL
                hdnImageUrl.Value = ResolveUrl(p.ImageURl);
                txtProductDescription.InnerText = p.ProductDescription;
            }

        }

        protected void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (ViewState["ProductKey"] != null)
            {
                int productKey = Convert.ToInt32(ViewState["ProductKey"]);

                Product objProduct = new Product();
                fnAssignValuesToObject(objProduct);

                objProduct.ProductKey = productKey;

                // ✅ KEEP OLD IMAGE
                objProduct.ImageURl = hdnImageUrl.Value;
               
                if (fnValidate())
                {
                    int retVal = ManageProductDetails.UpdateProduct(objProduct, username);

                    if (retVal == 1)
                    {
                        lblMessage.Text = "Product updated successfully.";
                        lblMessage.CssClass = "text-success";
                    }
                    else
                    {
                        lblMessage.Text = "Failed to update product.";
                        lblMessage.CssClass = "text-danger";
                    }
                }
            }
        }


        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageProducts.aspx");
        }

        private void BindCategoryDropdown() 
        {
            string lookupCode = "PRDT";

            DataTable dtCategories = Lookup.GetProductCategories(lookupCode);

            if (dtCategories != null && dtCategories.Rows.Count > 0)
            {
                ddlCategory.DataSource = dtCategories;
                ddlCategory.DataTextField = "LKP_DESC";   // Display text
                ddlCategory.DataValueField = "LKP_KEY";   // Value (key)

                ddlCategory.DataBind();
            }

            ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
        }
        private void fnAssignValuesToObject(Product objProduct)
        {
            objProduct.ProductName = txtProductName.Text;
            objProduct.Price = Convert.ToDecimal(txtProductPrice.Text);
            objProduct.DiscountedPrice = Convert.ToDecimal(txtDiscountedPrice.Text);
            objProduct.Brand = txtBrand.Text;

            if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
                objProduct.ProductCategorykey = Convert.ToInt32(ddlCategory.SelectedValue);
            objProduct.ProductDescription = txtProductDescription.InnerText;
        }
        public bool fnValidate()
        {
            //some validation logic for input fields
            if (string.IsNullOrEmpty(txtProductName.Text) || string.IsNullOrEmpty(txtProductPrice.Text))
            {
                lblMessage.Text = "❌ Please enter product name and price.";
                return false;
            }
            return true;

        }
        public void Clearfields()
        {


            // Optional: clear fields
            txtProductName.Text = "";
            txtProductPrice.Text = "";
            txtBrand.Text = "";
            txtProductDescription.InnerText = "";
            txtDiscountedPrice.Text = "";
            ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
        }
    }
}