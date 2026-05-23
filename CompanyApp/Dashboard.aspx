<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="CompanyApp.Dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Dashboard</h2>

        <asp:Label ID="lblWelcome" runat="server" Font-Size="Large" ForeColor="Green"></asp:Label>

        <br /><br />

        <!-- Navigation Buttons -->
        <asp:Button ID="btnEmployee" runat="server" Text="Employee Module" OnClick="btnEmployee_Click" />
        <asp:Button ID="btnProduct" runat="server" Text="Product Module" OnClick="btnProduct_Click" />
        <asp:Button ID="btnCustomer" runat="server" Text="Customer Module" OnClick="btnCustomer_Click" />
        <asp:Button ID="btnSupplier" runat="server" Text="Supplier Module" OnClick="btnSupplier_Click" />

        <br /><br />

        <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" />

    </form>
</body>
</html>
