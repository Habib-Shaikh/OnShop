<%@ Page Title="" Language="C#" MasterPageFile="~/pages/MasterPages/BaseMasterPage.Master" AutoEventWireup="true" CodeBehind="Unauthorized.aspx.cs" Inherits="MyShop.pages.Unauthorized" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Access Denied</h2>
    <p>You do not have permission to access this page.</p>
    <a href="Index.aspx">Go Back</a>
</asp:Content>
