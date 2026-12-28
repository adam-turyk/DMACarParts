using System;
using System.Web.UI;
using ClassLibrary;

public partial class CustomersConfirmDelete : System.Web.UI.Page
{
    Int32 CustomerID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["CustomerID"] != null)
        {
            CustomerID = Convert.ToInt32(Session["CustomerID"]);
        }
        else
        {
            Response.Redirect("CustomersList.aspx");
        }
    }
    protected void btnYes_Click(object sender, EventArgs e)
    {
        clsCustomersCollection Customers = new clsCustomersCollection();

        Customers.ThisCustomer = new clsCustomers();
        Customers.ThisCustomer.CustomerId = CustomerID;

        Customers.Delete();

        Response.Redirect("CustomersList.aspx");
    }
    protected void btnNo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CustomersList.aspx");
    }
}