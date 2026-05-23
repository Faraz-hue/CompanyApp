<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Customer.aspx.cs" Inherits="CompanyApp.Customer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Customer Management</h2>

        Customer ID:
        <asp:TextBox ID="txtId" runat="server"></asp:TextBox>
        <br /><br />

        Customer Name:
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
        <br /><br />

        Phone:
        <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
        <br /><br />

        <!-- Buttons -->
        <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
        <asp:Button ID="btnViewAll" runat="server" Text="View All" OnClick="btnViewAll_Click" />

        <br /><br />

        <asp:GridView ID="GridView1" runat="server"></asp:GridView>

    </form>
</body>
</html>
