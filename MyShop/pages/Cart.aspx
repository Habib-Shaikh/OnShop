<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="MyShop.pages.Cart" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">

        <div class="card shadow-lg">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">🛒 Your Shopping Cart</h4>
            </div>

            <div class="card-body">

                <asp:GridView ID="gvCartProducts" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover table-striped align-middle"
                    EmptyDataText="No Products In Cart">

                    <Columns>

                        <%-- Product Image --%>
                        <asp:TemplateField HeaderText="Product">
                            <ItemTemplate>
                                <asp:Image ID="imgProduct" runat="server"
                                    CssClass="img-thumbnail"
                                    ImageUrl='<%# Eval("ImageURl") %>'
                                    Width="80px"
                                    Height="80px" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%-- Product Name --%>
                        <asp:BoundField DataField="ProductName" HeaderText="Product Name" />

                        <%-- Price --%>
                        <asp:BoundField DataField="Price" HeaderText="Price"
                            DataFormatString="₹ {0:N2}" />

                        <%-- Quantity --%>
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />

                        <%-- Date Added --%>
                        <asp:BoundField DataField="AddedCartFrom"
                            HeaderText="Added On"
                            DataFormatString="{0:dd-MMM-yyyy}" />

                        <%-- Delete Action --%>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnDelete" runat="server"
                                    CommandName="Delete"
                                    CommandArgument='<%# Eval("ProductKey") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    Text="Remove"
                                    OnClientClick="return confirm('Are you sure you want to remove this item from the cart?');"
                                    OnClick="btnDelete_Click" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
