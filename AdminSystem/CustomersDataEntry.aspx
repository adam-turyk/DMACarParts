<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomersDataEntry.aspx.cs" Inherits="_1_DataEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>

<body>
    <form id="form1" runat="server">
        <div></div>

        <asp:Label ID="lblCustomerId" runat="server" style="z-index: 1; left: 17px; top: 63px; position: absolute" Text="Customer ID" height="22px" width="100"></asp:Label>
        <asp:TextBox ID="txtCustomerId" runat="server" ReadOnly="True" style="z-index: 1; top: 59px; position: absolute; left: 135px" width="168px"></asp:TextBox>
        <asp:Label ID="lblFullName" runat="server" style="z-index: 1; left: 17px; top: 102px; position: absolute" Text="Full Name"></asp:Label>
        <asp:TextBox ID="txtFullName" runat="server" style="z-index: 1; left: 135px; top: 97px; position: absolute" width="168px"></asp:TextBox>
        <asp:Label ID="lblPhoneNumber" runat="server" style="z-index: 1; left: 17px; top: 138px; position: absolute" Text="Phone Number" height="22px"></asp:Label>
        <asp:TextBox ID="txtPhoneNumber" runat="server" style="z-index: 1; left: 135px; top: 134px; position: absolute" width="168px"></asp:TextBox>
        <asp:Label ID="lblEmailAddress" runat="server" style="z-index: 1; left: 17px; top: 168px; position: absolute" Text="Email Address" height="22px"></asp:Label>
        <asp:TextBox ID="txtEmailAddress" runat="server" style="z-index: 1; left: 136px; top: 167px; position: absolute" width="168px"></asp:TextBox>
        <asp:Label ID="lblPassword" runat="server" style="z-index: 1; left: 17px; top: 208px; position: absolute" Text="Password" height="22px"></asp:Label>
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" style="z-index: 1; left: 135px; top: 210px; position: absolute" width="168px"></asp:TextBox>
        <asp:Label ID="lblDateCreated" runat="server" style="z-index: 1; left: 17px; top: 242px; position: absolute" Text="Date Created" height="22px"></asp:Label>
        <asp:TextBox ID="txtDateCreated" runat="server" style="z-index: 1; left: 134px; top: 247px; position: absolute"></asp:TextBox>
        <asp:CheckBox ID="chkEmailVerified" runat="server" style="z-index: 1; left: 88px; top: 296px; position: absolute" Text="Email Verified" />
        <asp:Label ID="lblError" runat="server" style="z-index: 1; left: 26px; top: 328px; position: absolute"></asp:Label>
        <asp:Button ID="ButtonOK" runat="server" OnClick="ButtonOK_Click" style="z-index: 1; left: 79px; top: 378px; position: absolute" Text="Ok" />
        <asp:Button ID="ButtonCancel" runat="server" OnClick="ButtonCancel_Click" style="z-index: 1; top: 378px; position: absolute; left: 143px" Text="Cancel" />

    </form>
</body>
</html>