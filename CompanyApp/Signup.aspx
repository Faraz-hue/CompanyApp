<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="CompanyApp.Signup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>User Signup</h2>

        Username:
        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox>
        <br /><br />

        Password:
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        Role:
        <asp:DropDownList ID="ddlRole" runat="server" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
            <asp:ListItem>Employee</asp:ListItem>
            <asp:ListItem>Customer</asp:ListItem>
            <asp:ListItem>Supplier</asp:ListItem>
            <asp:ListItem>Admin</asp:ListItem>
        </asp:DropDownList>

        <br /><br />

        <asp:Button ID="btnSignup" runat="server" Text="Signup" OnClick="btnSignup_Click" />

        <br /><br />

        <asp:Label ID="lblMsg" runat="server" ForeColor="Green"></asp:Label>

    </form>
</body>
</html>
