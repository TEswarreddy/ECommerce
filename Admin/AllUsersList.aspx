<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AllUsersList.aspx.cs" Inherits="ECommerce.Admin.AllUsersList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Available Users</h2>
    <asp:GridView ID="usersList" runat="server" OnLoad="usersList_Load" Width="208px">
    </asp:GridView>
</asp:Content>
