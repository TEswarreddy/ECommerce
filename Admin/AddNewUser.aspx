<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AddNewUser.aspx.cs" Inherits="ECommerce.Admin.AddNewUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style4 {
            width: 100%;
        }
        .auto-style5 {
            width: 226px;
        }
        .auto-style6 {
            width: 249px;
        }
        .auto-style7 {
            width: 226px;
            height: 26px;
        }
        .auto-style8 {
            width: 249px;
            height: 26px;
        }
        .auto-style9 {
            height: 26px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <h2>Add New User</h2>
    </div>

    <table align="center" class="auto-style4">
        <tr>
            <td class="auto-style7">Enter the User Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
            <td class="auto-style8">
                <asp:TextBox ID="txtName" runat="server" Width="220px"></asp:TextBox>
            </td>
            <td class="auto-style9">
                <asp:RequiredFieldValidator ID="nameValidation" runat="server" ControlToValidate="txtName" ErrorMessage="Requred User Name" SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">Enter The Date Of Birth (DOB) </td>
            <td class="auto-style6">
                <asp:TextBox ID="dob" runat="server" TextMode="Date" Width="221px"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="dobValidation" runat="server" ControlToValidate="dob" ErrorMessage="Required DOB" SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">Enter the Email</td>
            <td class="auto-style6">
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" Width="222px"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="emailValidation" runat="server" ControlToValidate="txtEmail" ErrorMessage="Required email" SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">Enter the Mobile Number</td>
            <td class="auto-style6">
                <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" TextMode="Number" Width="221px"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="numberValidation" runat="server" ControlToValidate="txtMobile" ErrorMessage="Required mobile number" SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">Gender</td>
            <td class="auto-style6">
                <asp:DropDownList ID="gender" runat="server" Height="20px" Width="225px">
                    <asp:ListItem Value="M">Male</asp:ListItem>
                    <asp:ListItem Value="F">Female</asp:ListItem>
                    <asp:ListItem Value="C">CrossGender</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style5">Enter the Password </td>
            <td class="auto-style6">
                <asp:TextBox ID="txtpassword" runat="server" Height="25px" TextMode="Password" Width="219px"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="passwordValidation" runat="server" ControlToValidate="txtpassword" ErrorMessage="Required Password" SetFocusOnError="True" ValidateRequestMode="Enabled">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">Choose the Role</td>
            <td class="auto-style6">
                <asp:DropDownList ID="role" runat="server" Height="43px" Width="226px">
                    <asp:ListItem Value="1">Administrator</asp:ListItem>
                    <asp:ListItem Value="2">Customer</asp:ListItem>
                    <asp:ListItem Value="3">Vendor</asp:ListItem>
                    <asp:ListItem Value="4">CustomerCare</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="roleValidation" runat="server" ControlToValidate="role" ErrorMessage="Required role" SetFocusOnError="True">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="auto-style5">&nbsp;</td>
            <td class="auto-style6">
                <asp:Button ID="addButton" runat="server" OnClick="addButton_Click" Text="Submit" />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>

    <asp:Label ID="result" runat="server"></asp:Label>

    <asp:ValidationSummary ID="ValidationSummary" runat="server" HeaderText="Here Below Errors:" />

</asp:Content>
