<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateProduct.aspx.cs" Inherits="MyShop.pages.AdminPages.CreateProduct" %>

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
        .product-container {
            max-width: 80%;
            margin: 30px auto;
            background-color: #fff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .product-title {
            text-align: center;
            font-size: 22px;
            font-weight: bold;
            color: #333;
            margin-bottom: 20px;
        }

        .form-group {
            margin-bottom: 15px;
        }

        label {
            display: block;
            font-weight: 600;
            margin-bottom: 5px;
        }
        .is-invalid {
            border: 1px solid red !important;
            background-color: #fff0f0;
        }

        .success-message {
            color: green;
            font-weight: bold;
            margin-top: 10px;
            display: block;
        }

        .btn-submit {
            margin-top: 15px;
            background: #007bff;
            color: #fff;
            border: none;
            padding: 8px 16px;
            border-radius: 5px;
            cursor: pointer;
        }
    </style>

    <script>
        function validateAddProductForm() {
            var isValid = true;

            // Get values
            var productName = $("#<%= txtProductName.ClientID %>").val().trim();
            var productPrice = $("#<%= txtProductPrice.ClientID %>").val().trim();
            var productImage = $("#<%= fileProductImg.ClientID %>").val().trim();

            // Reset previous error styles
            $(".form-control").removeClass("is-invalid");

            // Product Name validation
            if (productName === "") {
                $("#<%= txtProductName.ClientID %>").addClass("is-invalid");
                isValid = false;
            }

            // Product Price validation
            if (productPrice === "") {
                $("#<%= txtProductPrice.ClientID %>").addClass("is-invalid");
                isValid = false;
            }

            // Product Image validation
            if (productImage === "") {
                $("#<%= fileProductImg.ClientID %>").addClass("is-invalid");
                isValid = false;
            }

            // Prevent postback if invalid
            if (!isValid) {
                alert("Please fill all required fields before saving the product.");
            }

            return isValid;
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div class="product-container">
            <div class="product-title">Create Product</div>

            <div class="row">
                <!-- Product Name -->
                <div class="form-group  col-4">
                    <label for="txtProductName">Product Name:</label>
                    <asp:TextBox ID="txtProductName" CssClass="form-control" runat="server" placeholder="Enter product name"></asp:TextBox>
                </div>
                <!-- Category Dropdown -->
                <div class="form-group col-4">
                    <label for="ddlCategory">Category:</label>
                    <asp:DropDownList ID="ddlCategory" CssClass="form-control" runat="server">
                    </asp:DropDownList>
                </div>
                <!-- Brand -->
                <div class="form-group col-4">
                    <label for="txtBrand">Brand:</label>
                    <asp:TextBox ID="txtBrand" CssClass="form-control" runat="server" placeholder="Enter brand name"></asp:TextBox>
                </div>
            </div>

            <div class="row">
                <!-- Product Price -->
                <div class="form-group col-6">
                    <label for="txtProductPrice">Product Price:</label>
                    <asp:TextBox ID="txtProductPrice" CssClass="form-control" runat="server" TextMode="Number" placeholder="Enter product price"></asp:TextBox>
                </div>

                <!-- Discounted Price -->
                <div class="form-group col-6">
                    <label for="txtDiscountedPrice">Discounted Price:</label>
                    <asp:TextBox ID="txtDiscountedPrice" CssClass="form-control" runat="server" TextMode="Number" placeholder="Enter discounted price"></asp:TextBox>
                </div>
            </div>

            <!-- Product Image -->
            <div class="form-group">
                <label for="fileProductImg">Product Image:</label>
                <asp:FileUpload ID="fileProductImg" CssClass="form-control" runat="server" />
            </div>
            <!-- Product Description -->
            <div class="form-group">
                <textarea id="txtProductDescription" runat="server" cols="20" rows="2" class="form-control"></textarea>
            </div>

            <!-- Back Button -->
            <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-secondary" OnClick="btnBack_Click" />

            <!-- Save Button -->
            <asp:Button ID="btnSaveProduct" runat="server" Text="Save Product" CssClass="btn-submit" OnClick="btnSaveProduct_Click" OnClientClick="return validateAddProductForm();" />

            <!-- Message -->
            <asp:Label ID="lblMessage" runat="server" CssClass="success-message"></asp:Label>
        </div>
    </form>
</body>
</html>
