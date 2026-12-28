using System;
using System.Web.UI;
using ClassLibrary;

public partial class _1Viewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        clsOrder AnOrder = (clsOrder)Session["AnOrder"];

        if (AnOrder != null)
        {
            lblDisplay.Text =
                "Order ID: " + AnOrder.OrderID + "<br />" +
                "Customer ID: " + AnOrder.CustomerID + "<br />" +
                "Order Date: " + AnOrder.OrderDate.ToShortDateString() + "<br />" +
                "Total Amount: £" + AnOrder.TotalAmount;
        }
        else
        {
            lblDisplay.Text = "No order data found.";
        }
    }
}