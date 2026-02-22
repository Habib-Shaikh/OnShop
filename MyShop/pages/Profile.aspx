<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="MyShop.pages.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">
        <div class="row">

            <!-- LEFT SIDE - 4 Columns -->
            <div class="col-md-4">
                <div class="card shadow-sm p-4">

                    <!-- Profile Image -->
                    <div class="text-center mb-4">
                        <asp:Image ID="imgProfile"
                            runat="server"
                            CssClass="img-fluid rounded-circle mb-3"
                            Width="150px" Height="150px"
                             />

                        <asp:FileUpload ID="fuProfileImage"
                            runat="server"
                            CssClass="form-control" />
                    </div>

                    <h5 class="fw-bold mb-3">Personal Details</h5>

                    <!-- Username -->
                    <div class="mb-3">
                        <label class="form-label">Username</label>
                        <asp:TextBox ID="txtUsername"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true"></asp:TextBox>
                    </div>

                    <!-- Email -->
                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            ReadOnly="true"></asp:TextBox>
                    </div>

                    <!-- Name -->
                    <div class="mb-3">
                        <label class="form-label">FirstName</label>
                        <asp:TextBox ID="txtFirstName"
                            runat="server"
                            CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">MiddleName</label>
                        <asp:TextBox ID="txtMiddleName"
                            runat="server"
                            CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">LastName</label>
                        <asp:TextBox ID="txtLastName"
                            runat="server"
                            CssClass="form-control"></asp:TextBox>
                    </div>

                    <!-- Contact -->
                    <div class="mb-3">
                        <label class="form-label">Contact Number</label>
                        <asp:TextBox ID="txtContact"
                            runat="server"
                            CssClass="form-control"></asp:TextBox>
                    </div>

                    <!-- Personal Details Submit -->
                    <div class="d-grid">
                        <asp:Button ID="btnUpdatePersonal"
                            runat="server"
                            Text="Update Personal Details"
                            CssClass="btn btn-primary" OnClick="btnUpdatePersonal_Click" />
                    </div>

                </div>
            </div>


            <!-- RIGHT SIDE - 8 Columns -->
            <div class="col-md-8">
                <div class="card shadow-sm p-4">

                    <div class="card shadow-sm p-4 m-2">
                        <h5 class="fw-bold mb-4">Address Details</h5>

                        <!-- Address Line 1 -->
                        <div class="mb-3">
                            <label class="form-label">Address Line 1</label>
                            <asp:TextBox ID="txtAddress1"
                                runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                        <!-- Address Line 2 -->
                        <div class="mb-3">
                            <label class="form-label">Address Line 2</label>
                            <asp:TextBox ID="txtAddress2"
                                runat="server"
                                CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="row">
                            <!-- City -->
                            <div class="col-md-6 mb-3">
                                <label class="form-label">City</label>
                                <asp:TextBox ID="txtCity"
                                    runat="server"
                                    CssClass="form-control"></asp:TextBox>
                            </div>

                            <!-- State -->
                            <div class="col-md-6 mb-3">
                                <label class="form-label">State</label>
                                <asp:TextBox ID="txtState"
                                    runat="server"
                                    CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row">
                            <!-- Pincode -->
                            <div class="col-md-6 mb-3">
                                <label class="form-label">Pincode</label>
                                <asp:TextBox ID="txtPincode"
                                    runat="server"
                                    CssClass="form-control"></asp:TextBox>
                            </div>

                            <!-- Country -->
                            <div class="col-md-6 mb-3">
                                <label class="form-label">Country</label>
                                <asp:TextBox ID="txtCountry"
                                    runat="server"
                                    CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Address Submit -->
                        <div class="d-grid">
                            <asp:Button ID="btnUpdateAddress"
                                runat="server"
                                Text="Update Address"
                                CssClass="btn btn-success" OnClick="btnUpdateAddress_Click" />
                        </div>
                    </div>


                    <!-- Change Password Section (Below Address) -->
                    <div class="card shadow-sm p-4 m-2">

                        <h5 class="fw-bold mb-4 text-danger">Change Password</h5>

                        <div class="mb-3">
                            <label class="form-label">Current Password</label>
                            <asp:TextBox ID="txtCurrentPassword" runat="server"
                                CssClass="form-control"
                                TextMode="Password" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">New Password</label>
                            <asp:TextBox ID="txtNewPassword" runat="server"
                                CssClass="form-control"
                                TextMode="Password" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Confirm Password</label>
                            <asp:TextBox ID="txtConfirmPassword" runat="server"
                                CssClass="form-control"
                                TextMode="Password" />
                        </div>

                        <div class="d-grid">
                            <asp:Button ID="btnChangePassword" runat="server"
                                Text="Change Password"
                                CssClass="btn btn-danger" OnClick="btnChangePassword_Click" />
                        </div>

                    </div>
                </div>

            </div>

        </div>
    </div>

</asp:Content>
