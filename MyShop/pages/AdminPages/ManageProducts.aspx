<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageProducts.aspx.cs" Inherits="MyShop.pages.AdminPages.ManageProducts" %>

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


    <script>
        function deleteProduct(productKey) {
            if (!confirm("Delete this product?")) return;

            fetch("ManageProducts.aspx/DeleteProduct", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({ productKey: productKey })
            })
                .then(res => res.json())
                .then(data => {
                    if (data.d === true) {
                        alert("Product deleted successfully");
                        location.reload(); // simple refresh
                    } else {
                        alert("Delete failed");
                    }
                })
                .catch(err => {
                    alert("Error deleting product");
                    console.error(err);
                });
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">

        <!-- Search Section -->
        <div class="row m-3">
            <div class="col-md-10">
                <asp:TextBox
                    ID="txtSearch"
                    runat="server"
                    CssClass="form-control"
                    Placeholder="Search by product name or brand" />
            </div>

            <div class="col-1">
                <asp:Button
                    ID="btnSearch"
                    runat="server"
                    Text="Search"
                    CssClass="btn btn-success"
                    OnClick="btnSearch_Click" />
            </div>

            <div class="col-1">
                <asp:Button
                    ID="btnClear"
                    runat="server"
                    Text="Clear"
                    CssClass="btn btn-secondary"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <div class="container m-3 p-3">
            <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" Text="Create Products" OnClick="btnManageProduct_Click" />
        </div>
        <div class="p-3">
            <asp:GridView ID="gvProducts"
                runat="server"
                CssClass="table table-bordered table-hover"
                AutoGenerateColumns="false"
                EmptyDataText="No products found">

                <Columns>
                    <asp:BoundField DataField="ProductKey" HeaderText="#" />
                    <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
                    <asp:BoundField DataField="Brand" HeaderText="Brand" />
                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="₹ {0:N2}" />
                    <asp:BoundField DataField="DiscountedPrice" HeaderText="Discount" DataFormatString="₹ {0:N2}" />

                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <%--<button type="button" class="btn btn-info btn-sm" onclick="showProductImage('<%# Eval("ImageUrl") %>')">View Image</button>--%>

                            <button type="button" class="btn btn-info btn-sm"
                                onclick="showProductImage('<%# ResolveUrl(Eval("ImageUrl").ToString()) %>')">
                                View Image
                            </button>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <a href='EditProduct.aspx?id=<%# Eval("ProductKey") %>'
                                class="btn btn-sm btn-warning">Edit</a>

                            <button type="button"
                                class="btn btn-sm btn-danger"
                                onclick="deleteProduct(<%# Eval("ProductKey") %>)">
                                Delete
                            </button>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>


    </form>
    <!-- Image Modal -->
    <div class="modal fade" id="imageModal" tabindex="-1" aria-labelledby="imageModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="imageModalLabel">Product Image</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body text-center">
                    <img id="modalProductImage" src="" alt="Product Image" style="max-width: 100%; max-height: 400px;" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function showProductImage(imageUrl) {

            document.getElementById('modalProductImage').src = imageUrl;
            var myModal = new bootstrap.Modal(document.getElementById('imageModal'));
            myModal.show();
        }
    </script>
</body>
</html>
