using System;
using System.Web.UI;
using ClassLibrary;

public partial class _1_DataEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        clsOrder AnOrder = new clsOrder();

        string CustomerID = txtCustomerID.Text;
        string OrderDate = txtOrderDate.Text;
        string TotalAmount = txtTotalAmount.Text;

        string Error = "";

        Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);

        if (Error == "")
        {
            AnOrder.CustomerID = Convert.ToInt32(CustomerID);
            AnOrder.OrderDate = Convert.ToDateTime(OrderDate);
            AnOrder.TotalAmount = Convert.ToDecimal(TotalAmount);

            clsOrdersCollection OrdersList = new clsOrdersCollection();

            OrdersList.ThisOrder = AnOrder;

            OrdersList.Add();

            Response.Redirect("OrdersList.aspx");
        }
        else
        {
            lblError.Text = Error;
        }
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        clsOrder AnOrder = new clsOrder();

        Int32 OrderID = Convert.ToInt32(txtOrderID.Text);

        Boolean Found = AnOrder.Find(OrderID);

        if (Found == true)
        {
            txtOrderID.Text = AnOrder.OrderID.ToString();
            txtCustomerID.Text = AnOrder.CustomerID.ToString();
            txtOrderDate.Text = AnOrder.OrderDate.ToShortDateString();
            txtTotalAmount.Text = AnOrder.TotalAmount.ToString();
        }
        else
        {
            lblError.Text = "Order not found.";
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersList.aspx");
    }
}