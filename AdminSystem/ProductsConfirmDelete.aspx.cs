using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClassLibrary;

public partial class _1_ConfirmDelete : System.Web.UI.Page
{
    //variable to store the primary key with page level scope
    Int32 ProductID;

    protected void Page_Load(object sender, EventArgs e)
    {
        //get the primary key value from the session object
        ProductID = Convert.ToInt32(Session["ProductID"]);
    }

    protected void btnYes_Click(object sender, EventArgs e)
    {
        //create a new instance of the stock collection class
        clsStockCollection ProductBook = new clsStockCollection();
        //find the record to delete
        ProductBook.ThisStock.Find(ProductID);
        //delete the record
        ProductBook.Delete();
        //redirect back to the main page
        Response.Redirect("ProductsList.aspx");
    }

    protected void btnNo_Click(object sender, EventArgs e)
    {
        //redirect back to the main page
        Response.Redirect("ProductsList.aspx");
    }
}