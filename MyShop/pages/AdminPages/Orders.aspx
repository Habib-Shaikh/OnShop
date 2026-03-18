<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="MyShop.pages.AdminPages.Orders" %>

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
        .myorders-container {
            padding: 30px;
        }

        .order-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }

        .order-header {
            border-bottom: 1px solid #eee;
            padding-bottom: 10px;
            margin-bottom: 15px;
        }

        .order-id {
            font-weight: 600;
            color: #333;
        }

        .order-date {
            color: #777;
            font-size: 14px;
        }

        .product-img {
            width: 80px;
            height: 80px;
            object-fit: cover;
            border-radius: 6px;
        }

        .product-name {
            font-weight: 600;
        }

        .order-price {
            color: #28a745;
            font-weight: bold;
        }

        .status {
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
        }

        .status-delivered {
            background: #d4edda;
            color: #155724;
        }

        .status-pending {
            background: #fff3cd;
            color: #856404;
        }

        .view-btn {
            background: #007bff;
            color: white;
            padding: 6px 14px;
            border-radius: 5px;
            border: none;
        }

            .view-btn:hover {
                background: #0056b3;
                color: white;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container myorders-container">

            <h2 class="mb-4">My Orders</h2>

            <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound">

                <ItemTemplate>

                    <!-- ORDER CARD -->

                    <div class="order-card">

                        <div class="order-header d-flex justify-content-between">

                            <div>

                                <span class="order-id">Order ID : <%# Eval("TrackingNumber") %>
                                </span>
                                <br />
                                <span class="order-date">User : <%# Eval("Username") %>
                                </span>
                                <br />
                                <span class="order-date">Placed on :
                             <%# Convert.ToDateTime(Eval("PlacedOn")).ToString("dd MMM yyyy") %>
                                </span>



                            </div>

                            <div>

                                <span class="status status-delivered"><%# Eval("Status") %>
                                </span>

                            </div>

                        </div>

                        <asp:Repeater ID="rptProducts" runat="server">

                            <ItemTemplate>

                                <div class="row align-items-center">

                                    <div class="col-md-2">
                                        <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' class="product-img" />
                                    </div>

                                    <div class="col-md-6">
                                        <div class="product-name">
                                            Product Key : <%# Eval("ProductKey") %>
                                        </div>

                                        <div class="text-muted">
                                            Qty : <%# Eval("Quantity") %>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="order-price">
                                            ₹ <%# Eval("ProductPrice") %>
                                        </div>
                                    </div>

                                    <div class="col-md-2 text-end">

                                        <button type="button"
                                            class="view-btn"
                                            data-bs-toggle="modal"
                                            data-bs-target="#updateStatusModal"
                                            onclick="setOrderKey('<%# Eval("OrderKey") %>')">
                                            Action
                                        </button>

                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <!-- Update Status Modal -->
        <div class="modal fade" id="updateStatusModal" tabindex="-1" aria-labelledby="updateStatusLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="updateStatusLabel">Update Order Status</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label for="ddlStatus" class="form-label">Order Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                
                            </asp:DropDownList>
                        </div>
                        <div class="mb-3">
                            <label for="txtNotes" class="form-label">Notes (Optional)</label>
                            <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" Rows="3" TextMode="MultiLine" Placeholder="Add any notes about this order..."></asp:TextBox>
                        </div>
                        <asp:HiddenField ID="hdnOrderKey" runat="server" />
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        <asp:Button ID="btnUpdateStatus" runat="server" Text="Update Status" CssClass="btn btn-primary" OnClick="btnUpdateStatus_Click" />
                    </div>
                </div>
            </div>
        </div>

        <script>
            function setOrderKey(orderKey) {
                document.getElementById('<%= hdnOrderKey.ClientID %>').value = orderKey;
                document.getElementById('<%= ddlStatus.ClientID %>').value = '';
                document.getElementById('<%= txtNotes.ClientID %>').value = '';
            }
        </script>
    </form>
</body>
</html>
