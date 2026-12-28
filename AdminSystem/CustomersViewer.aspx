<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomersViewer.aspx.cs" Inherits="_1Viewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
    <h2>Customer Details</h2>

    <asp:Label ID="lblCustomerId" runat="server" /><br />
    <asp:Label ID="lblFullName" runat="server" /><br />
    <asp:Label ID="lblEmail" runat="server" /><br />
    <asp:Label ID="lblPassword" runat="server" /><br />
    <asp:Label ID="lblPhone" runat="server" /><br />
    <asp:Label ID="lblDateCreated" runat="server" /><br />
    <asp:Label ID="lblVerified" runat="server" /><br />

<asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
</div>
    </form>
</body>
</html>
