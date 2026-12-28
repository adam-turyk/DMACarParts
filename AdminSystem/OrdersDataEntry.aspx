<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersDataEntry.aspx.cs" Inherits="_1_DataEntry" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Orders Data Entry</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblOrderID" runat="server" Text="Order ID"></asp:Label>
            <asp:TextBox ID="txtOrderID" runat="server"></asp:TextBox>
            <asp:Button ID="btnFind" runat="server" Text="Find" OnClick="btnFind_Click" />

            <br /><br />

            <asp:Label ID="lblCustomerID" runat="server" Text="Customer ID"></asp:Label>
            <asp:TextBox ID="txtCustomerID" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblOrderDate" runat="server" Text="Order Date"></asp:Label>
            <asp:TextBox ID="txtOrderDate" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblTotalAmount" runat="server" Text="Total Amount"></asp:Label>
            <asp:TextBox ID="txtTotalAmount" runat="server"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

            <br /><br />

            <asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
        </div>
    </form>
</body>
</html>