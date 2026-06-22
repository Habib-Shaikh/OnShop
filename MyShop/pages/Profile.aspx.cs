using MyShop.DAL;
using MyShop.Manager;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages
{
    public partial class Profile : System.Web.UI.Page
    {
        #region "Declaration"
        public string username = string.Empty;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            username = SessionManager.Username;
            if (!IsPostBack)
            {
                if (username != null)
                {

                    List<Models.Profile> lstProfiles =
                        ManageUserDetails.GetUserProfile(username);

                    if (lstProfiles != null && lstProfiles.Count > 0)
                    {
                        BindProfile(lstProfiles[0]);
                    }
                }
                else
                {
                    Response.Redirect("~Pages/Login.aspx");
                }
            }
        }
        private void BindProfile(Models.Profile p)
        {
            if (p == null) return;

            txtUsername.Text = p.Username ;
            txtEmail.Text = p.EmailId ;

            txtFirstName.Text = p.FirstName ?? "";
            txtMiddleName.Text = p.MiddleName ?? "";
            txtLastName.Text = p.LastName ?? "";

            txtContact.Text = p.ContactNo ?? "";

            txtAddress1.Text = p.Address1 ?? "";
            txtAddress2.Text = p.Address2 ?? "";
            txtCity.Text = p.City ?? "";
            txtState.Text = p.State ?? "";
            txtPincode.Text = p.Pincode ?? "";
            txtCountry.Text = p.Country ?? "";

            imgProfile.ImageUrl = string.IsNullOrEmpty(p.UserImage)
                ? "~/Images/default-user.jpg"
                : p.UserImage;
        }

        protected void btnUpdatePersonal_Click(object sender, EventArgs e)
        {
            try
            {
                Models.Profile objProfile = new Models.Profile();

                string imagePath = null;
                string username = txtUsername.Text.Trim();

                // ===== IMAGE UPLOAD =====
                if (fuProfileImage.HasFile)
                {
                    string folder = Server.MapPath("~/Images/");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string extension = Path.GetExtension(fuProfileImage.FileName).ToLower();

                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                    {
                        string fileName = username + "_" + Guid.NewGuid().ToString() + extension;
                        string fullPath = Path.Combine(folder, fileName);

                        fuProfileImage.SaveAs(fullPath);

                        imagePath = "~/Images/" + fileName;

                        imgProfile.ImageUrl = imagePath; // show updated image
                    }
                }

                // Assign all textbox values
                fnAssignValuesToObject(objProfile);

                // If new image uploaded, update object image
                if (!string.IsNullOrEmpty(imagePath))
                {
                    objProfile.UserImage = imagePath;
                }

                // ===== DATABASE UPDATE =====
                int retValue = ManageUserDetails.UpdateUserData(objProfile);

                if (retValue == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Profile Updated Successfully ✅');", true);
                }
                else {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Someting went wrong ❌');", true);
                }      
         
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(),"alert", "alert('Error Occurred ❌');",true);
            }
        }

        private void fnAssignValuesToObject(Models.Profile objProfile)
        { 
            objProfile.Username = txtUsername.Text.Trim();
            objProfile.EmailId = txtEmail.Text.Trim();
            objProfile.FirstName = txtFirstName.Text.Trim();
            objProfile.MiddleName = txtMiddleName.Text.Trim();
            objProfile.LastName = txtLastName.Text.Trim();
            objProfile.ContactNo = txtContact.Text.Trim();
       
            objProfile.UserImage = imgProfile.ImageUrl; 



        }

        protected void btnUpdateAddress_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();

                Models.Profile objProfile = new Models.Profile
                {
                    Username = username,
                    Address1 = txtAddress1.Text.Trim(),
                    Address2 = txtAddress2.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = txtState.Text.Trim(),
                    Pincode = txtPincode.Text.Trim(),
                    Country = txtCountry.Text.Trim()
                };

                int result = ManageUserDetails.SaveUserLocation(objProfile);

                if (result == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Address Inserted Successfully ✅');",  true);
                }
                else if (result == 2)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Address Updated Successfully ✅');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Something went wrong ❌');", true);
                }
            }
            catch (Exception)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error Occurred ❌');", true);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text.Trim();
                string newPassword = txtNewPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();

                // Validation
                if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
                {
                    ShowMessage("Password cannot be empty ❌");
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    ShowMessage("New Password and Confirm Password do not match ❌");
                    return;
                }

                int result = ManageUserDetails.UpdatePassword(email, newPassword);

                if (result == 1)
                {
                    ShowMessage("Password Updated Successfully ✅");
                }
                else if (result == 0)
                {
                    ShowMessage("Email not found or password same ❌");
                }
                else
                {
                    ShowMessage("Error occurred while updating password ❌");
                }
            }
            catch
            {
                ShowMessage("Unexpected error ❌");
            }
        }
        private void ShowMessage(string message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('{message}');",true);
        }
    }
}