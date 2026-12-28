
﻿<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomersList.aspx.cs" Inherits="CustomersList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Customers List</title>
</head>

<body>

<form id="form1" runat="server">

    <div>

        <asp:ListBox ID="lstCustomers" runat="server" Height="300px" Width="400px"></asp:ListBox>

        <br /><br />

        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
        <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
        <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />

        <asp:TextBox ID="txtFilterEmail" runat="server"></asp:TextBox>
        <asp:Button ID="btnFilter" runat="server" Text="Filter"
         OnClick="btnFilter_Click" />

        <br /><br />

        <asp:Label ID="lblError" runat="server"></asp:Label>

    </div>

</form>

</body>

