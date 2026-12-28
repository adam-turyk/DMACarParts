using ClassLibrary;
using System;

public partial class CustomersList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack == false)
        {
            DisplayCustomers(GetLstCustomers());
        }
    }

    private System.Web.UI.WebControls.ListBox GetLstCustomers()
    {
        return lstCustomers;
    }

    void DisplayCustomers(System.Web.UI.WebControls.ListBox lstCustomers)
    {
        clsCustomersCollection Customers = new clsCustomersCollection();
        lstCustomers.DataSource = Customers.CustomerList;
        lstCustomers.DataValueField = "CustomerId";
        lstCustomers.DataTextField = "FullName";
        lstCustomers.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Session["CustomerID"] = -1;
        Response.Redirect("CustomersDataEntry.aspx");
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (lstCustomers.SelectedIndex != -1)
        {
            Session["CustomerID"] = lstCustomers.SelectedValue;
            Response.Redirect("CustomersDataEntry.aspx");
        }
        else
        {
            lblError.Text = "Please select a customer to edit.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (lstCustomers.SelectedIndex != -1)
        {
            Session["CustomerID"] = lstCustomers.SelectedValue;
            Response.Redirect("CustomersConfirmDelete.aspx");
        }
        else
        {
            lblError.Text = "Please select a customer to delete.";
        }
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        clsCustomersCollection Customers = new clsCustomersCollection();

        Customers.ReportByEmail(txtFilterEmail.Text);

        lstCustomers.DataSource = Customers.CustomerList;
        lstCustomers.DataValueField = "CustomerId";
        lstCustomers.DataTextField = "FullName";
        lstCustomers.DataBind();
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        if (lstCustomers.SelectedIndex != -1)
        {
            clsCustomersCollection Customers = new clsCustomersCollection();

            Customers.Find(Convert.ToInt32(lstCustomers.SelectedValue));

            Session["ACustomers"] = Customers.ThisCustomer;

            Response.Redirect("CustomersViewer.aspx");
        }
        else
        {
            lblError.Text = "Please select a customer to view.";
        }

    }
}