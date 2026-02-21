<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="ProductInformation.aspx.cs" Inherits="MyShop.pages.ProductInformation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- FontAwesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />

    <style>
        .product-image-wrapper {
            position: relative;
            display: inline-block;
        }

        .wishlist-icon {
            position: absolute;
            top: 10px;
            right: 10px;
            background: white;
            border-radius: 50%;
            padding: 8px;
            cursor: pointer;
            box-shadow: 0 2px 6px rgba(0,0,0,0.2);
        }

            .wishlist-icon i {
                color: #999;
                font-size: 22px;
                transition: 0.3s;
            }

                .wishlist-icon i.active {
                    color: red;
                }

        .product-image {
            width: 100%;
            max-width: 260px;
            border-radius: 10px;
        }

        #heartIcon {
            color: #999;
            transition: 0.3s;
        }

            #heartIcon.active {
                color: red;
            }
    </style>
    <style>
        .product-card {
            box-shadow: 0 4px 16px rgba(0,0,0,0.08);
            border-radius: 12px;
            transition: box-shadow 0.2s;
            margin-bottom: 24px;
        }
        .product-card:hover {
            box-shadow: 0 8px 32px rgba(0,0,0,0.15);
        }
        .product-image {
            width: 100%;
            max-width: 260px;
            height: auto;
            border-radius: 10px;
            margin-bottom: 16px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.07);
        }
        .price-label {
            font-size: 1.2rem;
            font-weight: 600;
        }
        .discount-label {
            color: #28a745;
            font-weight: 600;
        }
    </style>

    <div class="container py-4">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
        <div class="row g-4">
            <!-- Product Info Section -->
            <div class="col-md-4">
                <div class="card product-card h-100">
                    <div class="card-body text-center">
                        <div class="container mt-4">
                            <asp:HiddenField ID="hfProductKey" runat="server" />
                            <div class="product-image-wrapper">
                                <asp:Image ID="imgProduct" runat="server" CssClass="product-image" />
                                <!-- Heart Icon -->
                                <span class="wishlist-icon" onclick="addToWishlist()">
                                    <i id="heartIcon" class="fa-solid fa-heart "></i>
                                </span>
                            </div>
                        </div>

                        <%--<asp:Image ID="imgProduct" runat="server" CssClass="product-image mb-3" />--%>
                        <h5 class="card-title mb-2">
                            <asp:Label ID="lblProductName" runat="server" /></h5>
                        <p class="mb-1">
                            <b>Brand:</b>
                            <asp:Label ID="lblBrand" runat="server" />
                        </p>
                        <p class="mb-0">
                            <b>Product Key:</b>
                            <asp:Label ID="lblProductKey" runat="server" />
                        </p>
                    </div>
                </div>
            </div>

            <!-- Description Section -->
            <div class="col-md-5">
                <div class="card product-card h-100">
                    <div class="card-body">
                        <h5 class="card-title">Description</h5>
                        <p>
                            <asp:Label ID="lblDescription" runat="server" />
                        </p>
                        <hr />
                        <p>
                            <b>Category:</b>
                            <asp:Label ID="lblCategory" runat="server" />
                        </p>
                    </div>
                </div>
            </div>

            <!-- Price & Action Section -->
            <div class="col-md-3">
                <div class="card product-card h-100">
                    <div class="card-body text-center d-flex flex-column justify-content-center">
                        <h5 class="card-title">Price & Action</h5>
                        <p class="price-label mb-1">₹<asp:Label ID="lblPrice" runat="server" /></p>
                        <p class="discount-label mb-3">Discounted: ₹<asp:Label ID="lblDiscountPrice" runat="server" /></p>
                        <asp:Button ID="btnAddToCart" runat="server" CssClass="btn btn-primary btn-lg w-100" Text="Add to Cart" OnClick="btnAddToCart_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>

    <script>
        $(document).ready(function () {
            
            loadWishlistStatus();

        });

        function loadWishlistStatus() {

        var productKey = $('#<%= hfProductKey.ClientID %>').val();

            $.ajax({
                type: "POST",
                url: "ProductInformation.aspx/CheckWishlist",
                data: JSON.stringify({ productKey: productKey }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                  if (response.d === true) {
                      $("#heartIcon").addClass("active");
                  }
                  else {
                      $("#heartIcon").removeClass("active");
                  }

                }
            });

        }

        function addToWishlist() {

            var productKey = $('#<%= hfProductKey.ClientID %>').val();

            $.ajax({
                type: "POST",
                url: "ProductInformation.aspx/AddToWishlist",
                data: JSON.stringify({ productKey: productKey }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {

                    // WebMethod returns in response.d
                       if (response.d === true) {
                            $("#heartIcon").addClass("active");
                        }
                        else {
                            $("#heartIcon").removeClass("active");
                        }

                },

                error: function () {
                    alert("Wishlist Error");
                }
            });

        }

    </script>
</asp:Content>



