<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="WishList.aspx.cs" Inherits="MyShop.pages.WishList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">
        <h2 class="mb-4">My Wishlist</h2>

        <asp:Repeater ID="rptWishlist" runat="server" OnItemCommand="rptWishlist_ItemCommand">
            <ItemTemplate>
                <div class="card mb-3 shadow-sm">
                    <div class="row g-0 align-items-center">

                        <!-- Product Image -->
                        <div class="col-md-2 text-center">
                            <a href='<%# ResolveUrl("~/Pages/ProductInformation.aspx?ProductKey=" + Eval("ProductKey")) %>'>

                                <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>'
                                    class="img-fluid p-2"
                                    style="max-height: 120px;" />
                            </a>
                        </div>

                        <!-- Product Details -->
                        <div class="col-md-6">
                            <div class="card-body">

                                <h5 class="card-title mb-1">
                                    <%# Eval("ProductName") %>
                                </h5>
                                <p class="text-muted mb-1">
                                    Brand: <%# Eval("Brand") %>
                                </p>
                                <small class="text-secondary">Added On: <%# Eval("CreatedOn", "{0:dd-MMM-yyyy}") %>
                                </small>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="card-body">
                                <h6 class="text-success">₹ <%# Eval("Price") %>
                                </h6>
                            </div>

                        </div>

                        <!-- Remove Button -->
                        <div class="col-md-2 text-center">
                            <asp:Button ID="btnRemove"
                                runat="server"
                                Text="Remove"
                                CssClass="btn btn-danger"
                                CommandName="RemoveItem"
                                CommandArgument='<%# Eval("WishListKey") %>' />
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblEmpty"
            runat="server"
            CssClass="text-muted fs-5"
            Visible="false"
            Text="Your wishlist is empty." />

    </div>

</asp:Content>
