using ClassLibrary;

using System;

using System.Web.UI;



public partial class _1_DataEntry : System.Web.UI.Page

{

    Int32 CustomerID;
    string OriginalPassword;
    protected void Page_Load(object sender, EventArgs e)

    {
        CustomerID = Convert.ToInt32(Session["CustomerID"]);

        if (IsPostBack == false)
        {
            if (CustomerID != -1)
            {
                DisplayCustomer();
            }
        }
    }
    void DisplayCustomer()

    {
        clsCustomersCollection CustomerBook = new clsCustomersCollection();

        CustomerBook.Find(CustomerID);

        txtCustomerId.Text = CustomerBook.ThisCustomer.CustomerId.ToString();
        txtFullName.Text = CustomerBook.ThisCustomer.FullName;
        txtPhoneNumber.Text = CustomerBook.ThisCustomer.PhoneNumber;
        txtEmailAddress.Text = CustomerBook.ThisCustomer.EmailAddress;
        OriginalPassword = CustomerBook.ThisCustomer.Password;
        txtPassword.Text = "********";
        txtDateCreated.Text = CustomerBook.ThisCustomer.DateCreated.ToShortDateString();
        chkEmailVerified.Checked = CustomerBook.ThisCustomer.EmailVerified;

    }
    protected void ButtonOK_Click(object sender, EventArgs e)

    {
        clsValidation Validate = new clsValidation();

        string fullName = txtFullName.Text;
        string email = txtEmailAddress.Text;
        string password = txtPassword.Text;
        string phoneNumber = txtPhoneNumber.Text;
        string dateCreated = txtDateCreated.Text;

        string error = Validate.Valid(fullName, email, password, phoneNumber, dateCreated);

        if (error == "")
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.CustomerId = CustomerID;
            ACustomer.FullName = fullName;
            ACustomer.EmailAddress = email;

            if (txtPassword.Text == "********")
            {
                ACustomer.Password = OriginalPassword;
            }
            else
            {
                ACustomer.Password = password;
            }

            ACustomer.PhoneNumber = phoneNumber;
            ACustomer.DateCreated = Convert.ToDateTime(dateCreated);
            ACustomer.EmailVerified = chkEmailVerified.Checked;

            clsCustomersCollection CustomerBook = new clsCustomersCollection();

            CustomerBook.ThisCustomer = ACustomer;

            if (CustomerID == -1)
            {
                CustomerBook.Add();
            }
            else
            {
                CustomerBook.Update();
            }

            Response.Redirect("CustomersList.aspx");

        }
        else
        {
            lblError.Text = error;
        }
    }
    protected void ButtonCancel_Click(object sender, EventArgs e)

    {
        Response.Redirect("CustomersList.aspx");
    }

}