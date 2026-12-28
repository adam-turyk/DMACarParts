<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersList.aspx.cs" Inherits="OrdersList" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Orders List</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <asp:ListBox ID="lstOrdersList" runat="server" Width="350px" Height="200px"></asp:ListBox>

            <br /><br />

            <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
            <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />

            <br /><br />

            <asp:Label ID="lblFilter" runat="server" Text="Enter Customer ID"></asp:Label>
            <asp:TextBox ID="txtFilter" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnApplyFilter" runat="server" Text="Apply Filter" OnClick="btnApplyFilter_Click" />
            <asp:Button ID="btnClearFilter" runat="server" Text="Clear Filter" OnClick="btnClearFilter_Click" />

            <br /><br />

            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

        </div>
    </form>
</body>
</html>