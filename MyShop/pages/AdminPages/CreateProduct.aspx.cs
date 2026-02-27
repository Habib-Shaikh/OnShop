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
    public partial class CreateProduct : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        public decimal lkpddlSelectedProductkey;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Path).ToLower();
            username = SessionManager.Username;
            if (!IsPostBack)
            {
                txtDiscountedPrice.Text = "0";
                BindCategoryDropdown();
            }
        }

        protected void btnSaveProduct_Click(object sender, EventArgs e)
        {
            Product objProduct = new Product();
            fnAssignValuesToObject(objProduct);

            if (fnValidate())
            {
                try
                {
                    // Save image if uploaded
                    if (fileProductImg.HasFile)
                    {
                        string folderPath = Server.MapPath("~/Uploads/Products/");
                        if (!Directory.Exists(folderPath))
                            Directory.CreateDirectory(folderPath);

                        string fileName = Path.GetFileName(fileProductImg.FileName);
                        string savePath = Path.Combine(folderPath, fileName);
                        fileProductImg.SaveAs(savePath);

                        objProduct.ImageURl = "~/Uploads/Products/" + fileName;
                        // Database insert logic
                        int retValue = ManageProductDetails.CreateProduct(objProduct, username);
                        if (retValue == 1)
                        {
                            // Example only: Display success
                            lblMessage.Text = "✅ Product saved successfully!";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "✅ Please select a file";

                    }
                    Clearfields();

                }
                catch
                {
                    lblMessage.Text = "❌ Error saving product. Please try again.";
                }
            }
            else
            {
                lblMessage.Text = "inputs are not Validation";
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