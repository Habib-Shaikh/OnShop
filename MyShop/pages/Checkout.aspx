<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="MyShop.pages.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .checkout-card {
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        }

        .price-box {
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        }

        .text-green {
            color: #388e3c;
        }

        .strike {
            text-decoration: line-through;
            color: gray;
        }

        .section-title {
            font-weight: 600;
            font-size: 18px;
            margin-bottom: 15px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4 mb-5">
        <div class="row">

            <!-- LEFT SIDE -->
            <div class="col-lg-8">

                <!-- Address Section -->

                <div class="checkout-card mb-4">
                    <div class="section-title">Deliver To</div>

                    <h6 class="fw-bold">
                        <asp:Label ID="lblFullName" runat="server"></asp:Label>
                    </h6>

                    <p class="mb-1">
                        <asp:Label ID="lblAddressLine1" runat="server"></asp:Label><br />
                        <asp:Label ID="lblAddressLine2" runat="server"></asp:Label><br />
                        <asp:Label ID="lblCityStatePin" runat="server"></asp:Label>
                    </p>

                    <p class="mb-0">
                        📞
                        <asp:Label ID="lblMobile" runat="server"></asp:Label>
                    </p>
                </div>

                <div class="checkout-card">
                    <!-- Product Section -->
                    <asp:Repeater ID="rptCartProducts" runat="server">
                        <ItemTemplate>



                            <div class="row align-items-center">

                                <!-- Image -->
                                <div class="col-md-3 text-center">
                                    <asp:Image ID="imgProduct" runat="server"
                                        CssClass="img-thumbnail"
                                        ImageUrl='<%# Eval("ImageURl") %>'
                                        Width="120px"
                                        Height="120px" />
                                </div>

                                <!-- Product Details -->
                                <div class="col-md-6">
                                    <h5 class="fw-semibold"><%# Eval("ProductName") %>
                                    </h5>

                                    <p class="mb-1">Size: 34</p>

                                    <div>
                                        <span class="text-green fw-bold fs-5">₹<%# Eval("Price","{0:N2}") %></span>
                                        <span class="strike ms-2">₹<%# Eval("DiscountedPrice","{0:N2}") %></span>
                                        <span class="text-green ms-2">0% Off</span>
                                    </div>

                                    <p class="mt-2 text-success">
                                        <%--Express Delivery by Tomorrow, 11 PM--%>
                                        ✔ Delivery in 2 Days
                                    </p>
                                </div>

                                <!-- Quantity -->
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
                                </div>



                            </div>



                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- RIGHT SIDE (Price Details) -->
            <div class="col-lg-4">

                <div class="price-box">

                    <div class="section-title">Price Details</div>

                    <div class="d-flex justify-content-between">
                        <span>MRP</span>
                        <span>₹<asp:Label ID="lblTotalMRP" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between mt-2">
                        <span>Platform Fee</span>
                        <span>₹<asp:Label ID="lblPlatformFee" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between mt-2">
                        <span>Handling Fee</span>
                        <span>₹<asp:Label ID="lblHandlingFee" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between mt-2 ">
                        <span>Delivery Charges</span>
                        <span class="text-success">Free</span>
                    </div>

                    <div class="d-flex justify-content-between mt-2 text-green">
                        <span>Discount</span>
                        <span class="text-success">- ₹<asp:Label ID="lblDiscount" runat="server"></asp:Label></span>
                    </div>

                    <hr />

                    <div class="d-flex justify-content-between fw-bold fs-5">
                        <span>Total Amount</span>
                        <span>₹<asp:Label ID="lblTotalAmount" runat="server"></asp:Label></span>
                    </div>

                    <div class="mt-3 text-green fw-semibold">
                        You will save ₹<asp:Label ID="lblSavedAmount" runat="server"></asp:Label>
                        on this order
                    </div>


                    <asp:Button ID="btnContinue" runat="server" CssClass="btn btn-warning w-100 mt-4" Text="   Continue" OnClick="btnContinue_Click" />

                </div>

            </div>

        </div>
    </div>

</asp:Content>
