<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee.aspx.cs" Inherits="CompanyApp.Employee" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
        <form id="form1" runat="server">

        <h2>Employee Management</h2>

        ID:
        <asp:TextBox ID="txtId" runat="server"></asp:TextBox>
        <br /><br />

        Name:
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
        <br /><br />

        Email:
        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
        <br /><br />

        Monthly Salary:
<asp:TextBox ID="txtSalary" runat="server"></asp:TextBox>

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
<br /><br />

        <!-- Buttons -->
        <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
        <br /><br />

        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
        <asp:Button ID="btnViewAll" runat="server" Text="View All" OnClick="btnViewAll_Click" />

        <br /><br />

        <!-- Grid -->
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>

    </form>
</body>
</html>
