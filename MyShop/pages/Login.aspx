<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MyShop.Pages.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .login-container {
            max-width: 400px;
            margin: 60px auto;
            padding: 25px;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }
        .modal-dialog {
            width: 100%;
            max-width: 400px;
        }
        .modal-content {
            max-height: 80vh;
            overflow-y: auto;
        }
        .modal-body {
            max-height: 60vh;
            overflow-y: auto;
        }
    </style>
    <script type="text/javascript">
        function ValidateInput() {
            var loginId = document.getElementById('<%= txtUsername.ClientID %>').value.trim();
            var password = document.getElementById('<%= txtPassword.ClientID %>').value.trim();
            var messageLabel = document.getElementById('<%= lblMessage.ClientID %>');
            if (loginId === "") {
                messageLabel.innerText = "Please enter your username";
                return false;
            }
            if (password === "") {
                messageLabel.innerText = "Please enter your Password.";
                return false;
            }
            messageLabel.innerText = ""; // Clear any previous messages
            return true;
        }

    </script>

    <script>
        function sendOTP() {
            var email = $("#txtEmail").val();
            $.ajax({
                type: "POST",
                url: "Login.aspx/SendOTP",
                data: JSON.stringify({ email: email }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    $("#lblEmailMsg").text(res.d).css("color", "green");
                    if (res.d && res.d.indexOf("OTP sent") !== -1) {
                        $("#emailSection").hide();
                        $("#otpSection").show();
                    }
                },
                error: function () {
                    $("#lblEmailMsg").text("Error sending OTP.").css("color", "red");
                }
            });
        }

        function verifyOTP() {
            var otp = $("#txtOTP").val();
            $.ajax({
                type: "POST",
                url: "Login.aspx/VerifyOTP",
                data: JSON.stringify({ otp: otp }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    if (res.d === "OK") {
                        $("#lblEmailMsg").text("OTP Verified!").css("color", "green");
                        $("#resetPanel").show();
                        $("#verifyOTPPanel").hide();
                    } else {
                        $("#lblEmailMsg").text(res.d).css("color", "red");
                    }
                }
            });
        }

        function resetPassword() {
            var newPwd = $("#txtNewPassword").val();
            var confirmPwd = $("#txtConfirmPassword").val();
            $.ajax({
                type: "POST",
                url: "Login.aspx/ResetPassword",
                data: JSON.stringify({ newPwd: newPwd, confirmPwd: confirmPwd }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    $("#lblEmailMsg").text(res.d).css("color", "green");
                }
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container d-flex flex-column ">
        <h3 class="text-center mb-4">Login</h3>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        <div class="mb-2">
            <label for="txtUsername" class="form-label">Username</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter Username"></asp:TextBox>
        </div>
        <div class="mb-2">
            <label for="txtPassword" class="form-label">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter password"></asp:TextBox>
        </div>
        <div class="text-end mb-2">
            <a href="#" data-bs-toggle="modal" data-bs-target="#forgetPasswordModal">Forget Password?</a>
        </div>

        <div class="d-grid">
            <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary" Text="Login" OnClientClick="return ValidateInput();" OnClick="btnLogin_Click" />
        </div>
        <p class="mt-2 text-center">
            Don’t have an account? <a href="Register.aspx">Register</a>
        </p>
    </div>

    <!-- Forget Password Modal -->
    <div class="modal fade" id="forgetPasswordModal" tabindex="-1" aria-labelledby="forgetPasswordLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" style="max-width: 40vw;">
            <div class="modal-content" style="height: 40vh;">
                <div class="modal-header">
                    <h5 class="modal-title" id="forgetPasswordLabel">Reset Password</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>

                <div class="modal-body d-flex flex-column">
                    <label id="lblEmailMsg" class="text-center"></label>

                    <div class="mb-2" id="verifyOTPPanel">
                        <!-- Step 1: Email (hidden after OTP sent) -->
                        <div class="mb-2" id="emailSection">
                            <input type="text" id="txtEmail" class="form-control mb-2" placeholder="Enter your registered email" />
                            <button type="button" class="btn btn-primary mt-1" onclick="sendOTP()">Send OTP</button>
                        </div>

                        <!-- Step 2: OTP (hidden initially) -->
                        <div class="mb-2" id="otpSection" style="display:none;">
                            <input type="text" id="txtOTP" class="form-control mb-2" placeholder="Enter OTP" />
                            <button type="button" class="btn btn-success mt-1" onclick="verifyOTP()">Verify OTP</button>
                        </div>
                    </div>

                    <!-- Step 3: Reset Password -->
                    <div class="mb-2" id="resetPanel" style="display: none;">
                        <input type="password" id="txtNewPassword" class="form-control mb-2" placeholder="Enter New Password" />
                        <input type="password" id="txtConfirmPassword" class="form-control mb-2" placeholder="Confirm New Password" />
                        <button type="button" class="btn btn-primary mt-1" onclick="resetPassword()">Reset Password</button>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
