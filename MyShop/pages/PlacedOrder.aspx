<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="PlacedOrder.aspx.cs" Inherits="MyShop.pages.PlacedOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .success-box {
            background-color: #e9f9ee;
            border: 2px solid #28a745;
            border-radius: 12px;
            padding: 40px;
            text-align: center;
            margin-top: 80px;
        }

        .success-icon {
            font-size: 70px;
            color: #28a745;
        }

        .order-title {
            font-size: 28px;
            font-weight: 600;
            margin-top: 10px;
        }

        .order-desc {
            color: #555;
            margin-top: 10px;
        }

        .order-buttons {
            margin-top: 25px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container">
        <div class="row justify-content-center">
            <div class="col-lg-6">

                <div class="success-box">

                    <div class="success-icon">
                        ✔
               
                    </div>

                    <div class="order-title">
                        Order Placed Successfully!
               
                    </div>

                    <div class="order-desc">
                        Thank you for shopping with us.  
                    Your order has been placed and will be delivered soon.
               
                    </div>

                    <div class="order-buttons">

                        <a href="MyOrders.aspx" class="btn btn-success me-2">View Orders
                    </a>

                        <a href="Index.aspx" class="btn btn-outline-success">Continue Shopping
                    </a>

                    </div>

                </div>

            </div>
        </div>
    </div>

</asp:Content>
