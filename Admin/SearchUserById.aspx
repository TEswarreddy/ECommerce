<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/AdminMaster.Master" AutoEventWireup="true" CodeBehind="SearchUserById.aspx.cs" Inherits="ECommerce.Admin.SearchUserById" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style4 {
            width: 100%;
            height: 43px;
        }
        .auto-style5 {
            width: 171px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table align="center" class="auto-style4">
        <tr>
            <td class="auto-style5">Enter the User Id</td>
            <td>
                <asp:TextBox ID="searchId" runat="server" TextMode="Number" Width="313px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="searchIdValidate" runat="server" ControlToValidate="searchId" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="search" runat="server" Height="23px" OnClick="search_Click" Text="Search" />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
    <div>

        <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="Errors :" Height="97px" />

    </div>
    <div>

        <asp:GridView ID="searchResult" runat="server">
        </asp:GridView>

    </div>
</asp:Content>
