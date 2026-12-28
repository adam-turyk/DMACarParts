using ClassLibrary;
using System;
using System.Web.UI;

public partial class CustomersLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        clsAddressUser AnUser = new clsAddressUser();

        string UserName = txtUserName.Text;
        string Password = txtPassword.Text;

        if (UserName == "")
        {
            lblError.Text = "Enter a username";
        }
        else if (Password == "")
        {
            lblError.Text = "Enter a password";
        }
        else
        {
            Boolean Found = AnUser.FindUser(UserName, Password);

            if (Found == true)
            {
                Response.Redirect("CustomersList.aspx");
            }
            else
            {
                lblError.Text = "Login details are incorrect. Please try again";
            }
        }
    }
}