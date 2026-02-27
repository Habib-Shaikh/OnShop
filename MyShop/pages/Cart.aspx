<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="MyShop.pages.Cart" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">

        <div class="card shadow-lg">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">🛒 Your Shopping Cart</h4>
            </div>

            <div class="card-body">
                <div class="row">
                    <div class="col-lg-8 col-md-7 col-12 mb-3 mb-lg-0">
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
                    <div class="col-lg-4 col-md-5 col-12">
                        <div class="cart-summary-box p-4 bg-light rounded shadow-sm h-100 d-flex flex-column justify-content-between">
                            <div>
                                <div class="fs-5 text-secondary mb-2 d-flex flex-column">
                                    <p>Processing Fee:<span class="fw-bold text-dark">₹0</span></p> 
                                    <p>Shipping Charges: <span class="fw-bold text-dark">₹0</span></p>
                                </div>
                                <div class="mb-3">
                                    <span class="fs-5 text-secondary">Total Amount:</span>
                                    <span class="fw-bold text-dark fs-4">
                                        ₹<asp:Label ID="lblTotalAmount" runat="server" Text='<%# Eval("total") %>'></asp:Label>
                                    </span>
                                </div>
                            </div>
                            <asp:Button ID="btnContinue" runat="server" CssClass="btn btn-success btn-lg w-100 mt-2" Text="Continue" OnClick="btnContinue_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>

</asp:Content>
