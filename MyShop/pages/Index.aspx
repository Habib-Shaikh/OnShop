<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="MyShop.Pages.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .tab-content {
            margin-top: 20px;
        }

        iframe {
            width: 100%;
            height: 600px;
            border: none;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }

        .nav-tabs .nav-link {
            font-weight: 600;
        }
    </style>
    <style>
        .product-list {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 20px;
            padding: 20px;
        }

        .product-card {
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
            width: 250px;
            padding: 15px;
            text-align: center;
            transition: transform 0.2s ease;
        }

            .product-card:hover {
                transform: translateY(-5px);
            }

            .product-card img {
                width: 100%;
                height: 180px;
                object-fit: cover;
                border-radius: 8px;
            }

        .product-name {
            font-size: 18px;
            font-weight: 600;
            color: #333;
            margin-top: 10px;
        }

        .product-price {
            color: #0078D7;
            font-weight: bold;
            font-size: 16px;
            margin-top: 5px;
        }

        .no-products {
            text-align: center;
            color: #999;
            font-size: 18px;
            margin-top: 50px;
        }

        .product-actions {
            display: flex;
            justify-content: space-between;
            margin-top: 12px;
        }

        .product-btn {
            flex: 1;
            background-color: #0078D7;
            color: white;
            border: none;
            padding: 8px 10px;
            border-radius: 6px;
            cursor: pointer;
            margin: 0 3px;
            font-size: 14px;
            transition: background-color 0.3s ease;
        }

            .product-btn:hover {
                background-color: #005a9e;
            }

        .buy-btn {
            background-color: #28a745;
        }

            .buy-btn:hover {
                background-color: #1e7e34;
            }

        .no-products {
            text-align: center;
            color: #999;
            font-size: 18px;
            margin-top: 50px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlAdmin" runat="server" Visible="false">
        <div class="container mt-4">

            <ul class="nav nav-tabs" id="myTab" role="tablist">
                <li class="nav-item" role="presentation">
                    <button class="nav-link active" id="tab1-tab" data-bs-toggle="tab" data-bs-target="#tab1"
                        type="button" role="tab">
                        Dashboard</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="tab2-tab" data-bs-toggle="tab" data-bs-target="#tab2"
                        type="button" role="tab">
                        Manage Products</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="tab3-tab" data-bs-toggle="tab" data-bs-target="#tab3"
                        type="button" role="tab">
                        Manage Users</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="tab4-tab" data-bs-toggle="tab" data-bs-target="#tab4"
                        type="button" role="tab">
                        Orders</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="tab5-tab" data-bs-toggle="tab" data-bs-target="#tab5"
                        type="button" role="tab">
                        Reports</button>
                </li>
            </ul>

            <div class="tab-content" id="myTabContent">
                <div class="tab-pane fade show active" id="tab1" role="tabpanel">
                    <iframe src="AdminPages/Dashboard.aspx"></iframe>
                </div>
                <div class="tab-pane fade" id="tab2" role="tabpanel">
                    <iframe src="AdminPages/ManageProducts.aspx"></iframe>
                </div>
                <div class="tab-pane fade" id="tab3" role="tabpanel">
                    <iframe src="AdminPages/ManageUsers.aspx"></iframe>
                </div>
                <div class="tab-pane fade" id="tab4" role="tabpanel">
                    <iframe src="AdminPages/Orders.aspx"></iframe>
                </div>
                <div class="tab-pane fade" id="tab5" role="tabpanel">
                    <iframe src="AdminPages/Reports.aspx"></iframe>
                </div>
            </div>

        </div>
    </asp:Panel>

    <asp:Panel ID="pnlUser" runat="server" Visible="false">

        <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
            <HeaderTemplate>
                <div class="product-list">
            </HeaderTemplate>

            <ItemTemplate>
                <!-- Clickable product card -->
                <div class="product-card" onclick="window.location.href='ProductInformation.aspx?ProductKey=<%# Eval("ProductKey") %>'" style="cursor: pointer;">
                    <!-- Properties showing to UI -->
                    <img src='<%# ResolveUrl(Eval("ImageURl").ToString()) %>' alt="Product Image" />
                    <div class="product-name"><%# Eval("ProductName") %></div>
                    <div class="product-price">₹ <%# Eval("Price") %></div>

                    <!-- Hidden fields for backend access -->
                    <asp:HiddenField ID="hdnProductName" runat="server" Value='<%# Eval("ProductName") %>' />
                    <asp:HiddenField ID="hdnProductPrice" runat="server" Value='<%# Eval("Price") %>' />
                    <asp:HiddenField ID="hdnProductImage" runat="server" Value='<%# Eval("ImageURl") %>' />

                    <!-- Actions button -->
                    <div class="product-actions">
                        <asp:Button ID="btnCart" runat="server" Text="Cart" CssClass="product-btn" CommandName="AddToCart" CommandArgument='<%# Eval("ProductKey") %>' />
                        <asp:Button ID="btnBuy" runat="server" Text="Buy" CssClass="product-btn buy-btn" CommandName="BuyNow" CommandArgument='<%# Eval("ProductKey") %>' />
                    </div>
                </div>

            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoProducts" runat="server" CssClass="no-products" Visible="false"
            Text="No products available at the moment."></asp:Label>

    </asp:Panel>
</asp:Content>
