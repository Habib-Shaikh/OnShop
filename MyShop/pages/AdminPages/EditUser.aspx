<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="MyShop.pages.AdminPages.EditUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <!-- jQuery (must be before Bootstrap JS) -->
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>

    <!-- Bootstrap JS Bundle (includes Popper) -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-4">

            <h3>Edit User</h3>

            <!-- Hidden UserId -->
            <asp:HiddenField ID="hfUserId" runat="server" />

            <div class="mb-3">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server"
                    CssClass="form-control"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label>Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server"
                    CssClass="form-control"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label>Contact</label>
                <asp:TextBox ID="txtContact" runat="server"
                    CssClass="form-control"
                    ReadOnly="true"></asp:TextBox>
            </div>

            <hr />



            <div class="card shadow-sm p-3 mb-3">
                <h6 class="fw-bold mb-3">User Permissions</h6>

                <div class="row">

                    <div class="col-md-3">
                        <asp:CheckBox ID="chkIsActive" runat="server" Text=" Active"
                            CssClass="form-check-input me-2" />
                    </div>

                    <div class="col-md-3">
                        <asp:CheckBox ID="chkIsLocked" runat="server" Text=" Locked"
                            CssClass="form-check-input me-2" />
                    </div>

                    <div class="col-md-3">
                        <asp:CheckBox ID="chkIsVisible" runat="server" Text=" Visible"
                            CssClass="form-check-input me-2" />
                    </div>

                    <div class="col-md-3">
                        <asp:CheckBox ID="chkIsDeleted" runat="server" Text=" Deleted"
                            CssClass="form-check-input me-2" />
                    </div>

                </div>
            </div>

            <div>
                <!-- Back Button -->
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
                <!-- Update Button -->
                <asp:Button ID="btnUpdate" runat="server" Text="Update User" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />

            </div>
        </div>


    </form>
</body>
</html>
