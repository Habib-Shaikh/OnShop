<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MyShop.Pages.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .register-container {
            max-width: 650px;
            margin: 60px auto;
            padding: 25px;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }
    </style>
    <script type="text/javascript">
        function validateRegisterForm() {
            var lblMessage = document.getElementById('<%= lblMessage.ClientID %>');
            lblMessage.innerText = ""; // clear previous message
            var username = document.getElementById('<%= txtUsername.ClientID %>').value.trim();
            var email = document.getElementById('<%= txtEmail.ClientID %>').value.trim();
            var password = document.getElementById('<%= txtPassword.ClientID %>').value;
            var confirmPassword = document.getElementById('<%= txtConfirmPassword.ClientID %>').value;


            if (username === "") {
                lblMessage.innerText = "Please choose a username.";
                return false;
            }
            if (email === "") {
                lblMessage.innerText = "Please enter your email.";
                return false;
            }
            // Simple email regex
            var emailPattern = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
            if (!emailPattern.test(email)) {
                lblMessage.innerText = "Please enter a valid email address.";
                return false;
            }
            if (password === "") {
                lblMessage.innerText = "Please enter a password.";
                return false;
            }
            if (password !== confirmPassword) {
                lblMessage.innerText = "Passwords do not match.";
                return false;
            }
            // All validations passed
            lblMessage.innerText = "";
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="register-container">
        <h3 class="text-center mb-4">Create Account</h3>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" class="text-center"></asp:Label>

        <div class="mb-3">
            <label for="txtUsername" class="form-label">Username <span class="text-danger">*</span></label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Choose a username"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label for="txtEmail" class="form-label">Email <span class="text-danger">*</span></label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter your email"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label for="txtPassword" class="form-label">Password <span class="text-danger">*</span></label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter password"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label for="txtConfirmPassword" class="form-label">Confirm Password <span class="text-danger">*</span></label>
            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm password"></asp:TextBox>
        </div>
        <div class="d-grid">
            <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-success" Text="Sign Up" OnClick="btnRegister_Click" OnClientClick="return validateRegisterForm();" />
        </div>
        <p class="mt-3 text-center">
            Already have an account? <a href="Login.aspx">Login</a>
        </p>
    </div>
</asp:Content>
