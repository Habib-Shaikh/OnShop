<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="MyShop.pages.Cart" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4 mb-5">

        <div class="row">

            <!-- LEFT SIDE - PRODUCT LIST -->
            <div class="col-lg-8">

                <div class="card shadow-sm border-0 rounded-3 mb-4">
                    <div class="card-header bg-white border-0">
                        <h5 class="fw-semibold mb-0">🛒 My Cart (
                            <asp:Label ID="lblItemCount" runat="server"></asp:Label>
                            Items) </h5>

                    </div>

                    <div class="card-body">


                        <asp:Repeater ID="rptCartProducts" runat="server">
                            <ItemTemplate>

                                <div class="row align-items-center border-bottom pb-3 mb-3">

                                    <!-- Image -->
                                    <div class="col-md-3 text-center">
                                        <asp:Image ID="imgProduct" runat="server"
                                            CssClass="img-thumbnail"
                                            ImageUrl='<%# Eval("ImageURl") %>'
                                            Width="120px"
                                            Height="120px" />
                                    </div>

                                    <!-- Details -->
                                    <div class="col-md-6">
                                        <h6 class="fw-semibold mb-1">
                                            <%# Eval("ProductName") %>
                                        </h6>

                                        <div>
                                            <span class="fw-bold fs-5 text-success">₹<%# Eval("Price","{0:N2}") %>
                                            </span>

                                            <span class="text-decoration-line-through text-muted ms-2">₹<%# Eval("DiscountedPrice","{0:N2}") %>
                                            </span>
                                            <span class="text-success ms-2">0% Off</span>
                                        </div>

                                        <p class="text-success mt-2 mb-0">
                                            ✔ Delivery in 2 Days
                                        </p>
                                    </div>

                                    <!-- Qty + Remove -->
                                    <div class="col-md-3 text-center">
                                        <label class="form-label">Qty</label>
                                        <asp:DropDownList ID="ddlQty"
                                            runat="server"
                                            CssClass="form-select mb-2"
                                            AutoPostBack="true"
                                            SelectedValue='<%# Eval("Quantity") %>'
                                            OnSelectedIndexChanged="ddlQty_SelectedIndexChanged">

                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>

                                        </asp:DropDownList>

                                        <asp:HiddenField ID="hfProductKey"
                                            runat="server"
                                            Value='<%# Eval("ProductKey") %>' />

                                        <asp:Button ID="btnDelete"
                                            runat="server"
                                            CommandArgument='<%# Eval("ProductKey") %>'
                                            CssClass="btn btn-sm btn-outline-danger w-100"
                                            Text="Remove"
                                            OnClick="btnDelete_Click" />
                                    </div>

                                </div>


                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>
            </div>

            <!-- RIGHT SIDE - PRICE SUMMARY -->
            <div class="col-lg-4">

                <div class="card shadow-sm border-0 rounded-3">

                    <div class="card-body">

                        <h6 class="fw-semibold mb-3">PRICE DETAILS</h6>

                        <div class="d-flex justify-content-between mb-2">
                            <span>Price (<asp:Label ID="lblItemCountForPriceSummary" runat="server"></asp:Label> items)</span>
                            <span>₹<asp:Label ID="lblTotalMRP" runat="server"></asp:Label></span>
                        </div>

                        <div class="d-flex justify-content-between mb-2">
                            <span>Discount</span>
                            <span class="text-success">- ₹<asp:Label ID="lblDiscount" runat="server"></asp:Label></span>
                        </div>


                        <div class="d-flex justify-content-between mb-2">
                            <span>Delivery Charges</span>
                            <span class="text-success">Free</span>
                        </div>

                        <hr />

                        <div class="d-flex justify-content-between fw-bold fs-5">
                            <span>Total Amount</span>
                            <span>₹<asp:Label ID="lblTotalAmount" runat="server"></asp:Label></span>
                        </div>

                        <p class="text-success mt-2">
                            You will save ₹<asp:Label ID="lblSavedAmount" runat="server"></asp:Label>
                            on this order
                        </p>


                        <asp:Button ID="btnContinue" runat="server" CssClass="btn btn-warning w-100 btn-lg mt-3" Text=" Continue to Checkout" OnClick="btnContinue_Click" />

                    </div>
                </div>

            </div>

        </div>
    </div>

</asp:Content>
