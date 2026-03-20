<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MyShop.pages.AdminPages.Dashboard" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
   <head runat="server">
      <title></title>
      <style>
         body {
         font-family: Arial;
         background: #f5f6fa;
         }
         .dashboard {
         width: 90%;
         margin: 30px auto;
         }
         .card-container {
         display: flex;
         justify-content: space-between;
         margin-bottom: 30px;
         gap: 20px;
         }
         .card {
         width: 23%;
         padding: 20px;
         border-radius: 10px;
         color: white;
         text-align: center;
         font-size: 18px;
         font-weight: bold;
         box-shadow: 0px 4px 10px rgba(0,0,0,0.1);
         }
         .card h2 {
         font-size: 32px;
         margin-top: 10px;
         }
         .bg-orders {
         background: #3498db;
         }
         .bg-cart {
         background: #f39c12;
         }
         .bg-wishlist {
         background: #e74c3c;
         }
         .bg-users {
         background: #2ecc71;
         }
         .panel {
         background: white;
         padding: 20px;
         border-radius: 10px;
         box-shadow: 0px 4px 10px rgba(0,0,0,0.1);
         }
         .panel h3 {
         margin-bottom: 15px;
         }
         .quick-actions button {
         padding: 10px 15px;
         margin: 5px;
         border: none;
         border-radius: 5px;
         cursor: pointer;
         background: #3498db;
         color: white;
         }
         .quick-actions button:hover {
         background: #2980b9;
         }
         .box-link {
         text-decoration: none; /* remove underline */
         color: white; /* match card text */
         display: inline-block;
         width: 100%;
         }
         .box-link:hover {
         text-decoration: none;
         color: #ecf0f1; /* slight hover effect */
         }
         /* Optional: make number more attractive */
         .box-link span,
         .box-link label {
         font-size: 32px;
         font-weight: bold;
         }
         .card {
         transition: 0.3s;
         cursor: pointer;
         }
         .card:hover {
         transform: scale(1.05);
         box-shadow: 0px 6px 15px rgba(0,0,0,0.2);
         }
      </style>
   </head>
   <body>
      <form id="form1" runat="server">
         <div>
            <div class="dashboard">
               <!-- Top Cards -->
               <div class="card-container">
                  <div class="card bg-orders">
                     Total Orders
                     <h2>
                        <asp:HyperLink ID="hlTotalOrders" runat="server"
                           NavigateUrl="~/pages/AdminPages/Orders.aspx"
                           CssClass="box-link">
                           <asp:Label ID="lblTotalOrders" runat="server"></asp:Label>
                        </asp:HyperLink>
                     </h2>
                  </div>
                  <div class="card bg-cart">
                     Cart Orders
                     <h2>
                        <asp:Label ID="lblCartOrders" runat="server" Text="0"></asp:Label>
                     </h2>
                  </div>
                  <div class="card bg-wishlist">
                     Wishlist Orders
                     <h2>
                        <asp:Label ID="lblWishlistOrders" runat="server" Text="0"></asp:Label>
                     </h2>
                  </div>
                  <div class="card bg-users">
                     Total Users
                     <h2>
                        <asp:HyperLink ID="hlTotalUserCount" runat="server"
                           NavigateUrl="~/pages/AdminPages/ManageUsers.aspx"
                           CssClass="box-link">
                           <asp:Label ID="lblTotalUsers" runat="server"></asp:Label>
                        </asp:HyperLink>
                     </h2>
                  </div>
               </div>
               <!-- Notification / Quick Actions -->
               <div class="panel">
                  <h3>Quick Actions</h3>
                  <hr />
                  <h3>Notifications</h3>
                  <asp:Repeater ID="rptNotifications" runat="server">
                     <ItemTemplate>
                        <div style="padding: 10px; border-bottom: 1px solid #eee;">
                           <%# Eval("Message") %>
                        </div>
                     </ItemTemplate>
                  </asp:Repeater>
               </div>
            </div>
         </div>
      </form>
   </body>
</html>