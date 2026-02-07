using MyShop.DAL;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.Pages
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            User objUser = new User();
            fnAssignValuesToObject(objUser);
            try
            {
                if (fnValidate())
                {
                    int retValue = ManageUserDetails.RegisterUserDetails(objUser);
                    if (retValue > 0)
                    {
                        lblMessage.Text = "User Registered Successfully";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        Response.Redirect("Login.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "Error while registering user";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }

            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;

            }
        }

        private void fnAssignValuesToObject(User objUser)
        {
            objUser.Username = txtUsername.Text.Trim();
            objUser.EmailId = txtEmail.Text.Trim();
            objUser.Password = txtPassword.Text.Trim();
            objUser.ConfirmPassword = txtConfirmPassword.Text.Trim();

        }
        private bool fnValidate()
        {
            //some validation logic for input fields
            return true;

        }
    }
}