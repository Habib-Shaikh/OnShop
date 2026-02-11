<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="MyShop.pages.AdminPages.ManageUsers" %>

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

    <style>
        .table-responsive-x {
            overflow-x: auto;
            width: 100%;
            -webkit-overflow-scrolling: touch;
        }
        .table-responsive-x table {
            min-width: 1200px; /* Adjust as needed for your columns */
            white-space: nowrap;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="p-3">
            <div class="table-responsive-x">
                <asp:GridView ID="gvUsers"
                    runat="server"
                    CssClass="table table-bordered table-hover"
                    AutoGenerateColumns="false"
                    EmptyDataText="No users found">

                    <Columns>
                        <asp:BoundField DataField="UserKey" HeaderText="#" />

                        <asp:BoundField DataField="Username" HeaderText="Username" />

                        <asp:BoundField DataField="FullName" HeaderText="Full Name" />

                        <asp:BoundField DataField="EmailId" HeaderText="Email" />

                        <asp:BoundField DataField="ContactNo" HeaderText="Contact" />

                        <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="UpdatedDate" HeaderText="Updated Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="LastAccessedOn" HeaderText="LastAccessedOn" DataFormatString="{0:dd-MMM-yyyy}" />

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IsLocked">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsLocked")) ? "Locked" : "Unlocked" %>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField DataField="FailedLoginAttempts" HeaderText="FailedLoginAttempts" />
                        <asp:TemplateField HeaderText="IsVisible">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsVisible")) ? "Visible" : "Invisible" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IsDeleted">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsDeleted")) ? "Deleted" : "NotDeleted" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <a href='EditUser.aspx?id=<%# Eval("UserKey") %>'
                                    class="btn btn-sm btn-warning">Edit</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </form>
</body>
</html>
