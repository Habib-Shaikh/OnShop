using MyShop.DAL;
using MyShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MyShop.pages.AdminPages
{
    public partial class EditUser : System.Web.UI.Page
    {
        #region Objects and Variables
        User ObjUser;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                     ObjUser = new User();
                    ObjUser.Userkey = Convert.ToInt32(Request.QueryString["id"]);
                    BindUserData(ObjUser.Userkey);
                }
            }

        }
        private void BindUserData(int userId)
        {
            User objUser = ManageUserDetails.LoadUser(userId);

            if (objUser != null)
            {
                hfUserId.Value = objUser.Userkey.ToString();
                txtUsername.Text = objUser.Username;
                txtFullName.Text = objUser.FullName;
                txtEmail.Text = objUser.EmailId;
                txtContact.Text = objUser.ContactNo;

                chkIsActive.Checked = objUser.IsActive;
                chkIsLocked.Checked = objUser.IsLocked;
                chkIsVisible.Checked = objUser.IsVisible;
                chkIsDeleted.Checked = objUser.IsDeleted;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageUsers.aspx");
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            User objUser = new User();

            objUser.Userkey = Convert.ToInt32(hfUserId.Value);
            objUser.IsActive = chkIsActive.Checked;
            objUser.IsLocked = chkIsLocked.Checked;
            objUser.IsVisible = chkIsVisible.Checked;
            objUser.IsDeleted = chkIsDeleted.Checked;

            int result = ManageUserDetails.UpdateUser(objUser);

            if (result == 1)
            {
                // Success Message
                ScriptManager.RegisterStartupScript(this, this.GetType(),  "msg", "alert('User Updated Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Update Failed');", true);
            }

        }
    }
}