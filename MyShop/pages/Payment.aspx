<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="MyShop.pages.Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .payment-option {
            padding: 18px;
            border-bottom: 1px solid #eee;
            cursor: pointer;
            background: #fff;
        }

            .payment-option:hover {
                background: #f5f5f5;
            }

            .payment-option.active {
                background: #e7f3ff;
                border-left: 4px solid #2874f0;
                font-weight: 600;
            }

        .payment-card {
            background: #fff;
            border-radius: 8px;
            padding: 25px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
        }

        .pay-btn {
            background: #f0c14b;
            border: none;
            padding: 12px;
            font-weight: 600;
            width: 100%;
            border-radius: 6px;
        }

        .summary-box {
            background: #f1f3f6;
            padding: 20px;
            border-radius: 8px;
        }
    </style>

    <div class="container mt-4 mb-5">
        <div class="row">

            <!-- LEFT SIDE -->
            <div class="col-lg-4">

                <div class="card">

                    <div class="payment-option active" onclick="showSection('card', this)">
                        💳 Credit / Debit / ATM Card
                    </div>

                    <div class="payment-option" onclick="showSection('cod', this)">
                        💵 Cash on Delivery
                    </div>

                    <div class="payment-option" onclick="showSection('gift', this)">
                        🎁 Gift Card
                    </div>

                    <div class="payment-option text-muted">
                        UPI (Unavailable)
                    </div>

                    <div class="payment-option text-muted">
                        EMI (Unavailable)
                    </div>

                </div>

            </div>

            <!-- MIDDLE CONTENT -->
            <div class="col-lg-4">

                <!-- CARD SECTION -->
                <div id="card" class="payment-card">

                    <h6 class="mb-3">Enter Card Details</h6>

                    <div class="mb-3">
                        <label>Card Number</label>
                        <input type="text" class="form-control" placeholder="XXXX XXXX XXXX XXXX">
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <label>Valid Thru</label>
                            <input type="text" class="form-control" placeholder="MM/YY">
                        </div>

                        <div class="col-6">
                            <label>CVV</label>
                            <input type="password" class="form-control" placeholder="CVV">
                        </div>
                    </div>

                    <button class="pay-btn mt-4">Pay ₹441</button>
                </div>


                <!-- COD SECTION -->
                <div id="cod" class="payment-card d-none">

                    <p>
                        Due to handling costs, a nominal fee of ₹9 will be charged.
                    Avoid this fee by paying online.
                    </p>

                   <%-- <button class="pay-btn mt-3">Place Order</button>--%>
                    <asp:Button ID="PlaceOrder" runat="server" CssClass="pay-btn mt-3" Text="Place Order" OnClick="btnPlaceOrder_Click" />
                </div>


                <!-- GIFT SECTION -->
                <div id="gift" class="payment-card d-none">

                    <label>Enter Gift Card Code</label>
                    <input type="text" class="form-control mb-3" placeholder="Gift Card Code">

                    <button class="btn btn-success w-100">Apply</button>
                </div>

            </div>
            <asp:HiddenField ID="hdfOrderKey" runat="server" />
             <asp:HiddenField ID="hdfCartItemKeys" runat="server" />

            <!-- RIGHT SIDE SUMMARY -->

            <div class="col-lg-4">

                <div class="summary-box">

                    <h6 class="mb-3">Price Details</h6>

                    <div class="d-flex justify-content-between">
                        <span>MRP</span>
                        <span>₹<asp:Label ID="lblMRP" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between">
                        <span>Platform Fee</span>
                        <span>₹<asp:Label ID="lblPlatformFee" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between">
                        <span>Handling Fee</span>
                        <span>₹<asp:Label ID="lblHandlingFee" runat="server"></asp:Label></span>
                    </div>

                    <div class="d-flex justify-content-between text-success">
                        <span>Discount</span>
                        <span>-₹<asp:Label ID="lblDiscount" runat="server"></asp:Label></span>
                    </div>

                    <hr>

                    <div class="d-flex justify-content-between fw-bold text-primary">
                        <span>Total Amount</span>
                        <span>₹<asp:Label ID="lblTotalAmount" runat="server"></asp:Label></span>
                    </div>

                </div>

            </div>
        </div>
    </div>


    <script>
        function showSection(sectionId, element) {

            // Hide all middle sections
            document.getElementById('card').classList.add('d-none');
            document.getElementById('cod').classList.add('d-none');
            document.getElementById('gift').classList.add('d-none');

            // Show selected
            document.getElementById(sectionId).classList.remove('d-none');

            // Remove active from all
            var options = document.querySelectorAll('.payment-option');
            options.forEach(function (item) {
                item.classList.remove('active');
            });

            // Add active to clicked
            element.classList.add('active');
        }
    </script>

</asp:Content>
