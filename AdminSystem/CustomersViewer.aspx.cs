using ClassLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _1Viewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ACustomers"] != null)
        {
            clsCustomers ACustomers = (clsCustomers)Session["ACustomers"];

            lblCustomerId.Text = ACustomers.CustomerId.ToString();
            lblFullName.Text = ACustomers.FullName;
            lblEmail.Text = ACustomers.EmailAddress;
            lblPassword.Text = "********";
            lblPhone.Text = ACustomers.PhoneNumber;
            lblDateCreated.Text = ACustomers.DateCreated.ToString();
            lblVerified.Text = ACustomers.EmailVerified.ToString();
        }
        else
        {
            lblFullName.Text = "No customer selected.";
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
       
        Response.Redirect("CustomersList.aspx");
    }
}
   

           