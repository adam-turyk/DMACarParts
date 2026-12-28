using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;


namespace ClassLibrary
{
    public class clsCustomers
    {
        private int mCustomerId;
        private string mFullName;
        private string mEmailAddress;
        private string mPassword;
        private string mPhoneNumber;
        private DateTime mDateCreated;
        private bool mEmailVerified;

        public int CustomerId
        {
            get { return mCustomerId; }
            set { mCustomerId = value; }
        }

        public string FullName
        {
            get { return mFullName; }
            set { mFullName = value; }
        }

        public string EmailAddress
        {
            get { return mEmailAddress; }
            set { mEmailAddress = value; }
        }

        public string Password
        {
            get { return mPassword; }
            set { mPassword = value; }
        }

        public string PhoneNumber
        {
            get { return mPhoneNumber; }
            set { mPhoneNumber = value; }
        }

        public DateTime DateCreated
        {
            get { return mDateCreated; }
            set { mDateCreated = value; }
        }

        public bool EmailVerified
        {
            get { return mEmailVerified; }
            set { mEmailVerified = value; }
        }

        public bool Find(int CustomerId)
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@CustomerId", CustomerId);
            DB.Execute("sproc_tblCustomers_FilterByCustomerId");

            if (DB.Count == 1)
            {

                mCustomerId = Convert.ToInt32(DB.DataTable.Rows[0]["CustomerID"]);
                mFullName = Convert.ToString(DB.DataTable.Rows[0]["FullName"]);
                mEmailAddress = Convert.ToString(DB.DataTable.Rows[0]["EmailAddress"]);
                mPassword = Convert.ToString(DB.DataTable.Rows[0]["Password"]);
                mPhoneNumber = Convert.ToString(DB.DataTable.Rows[0]["PhoneNumber"]);
                mDateCreated = Convert.ToDateTime(DB.DataTable.Rows[0]["DateCreated"]);
                mEmailVerified = Convert.ToBoolean(DB.DataTable.Rows[0]["EmailVerified"]);

                return true;
            }

            return false;
        }

        public string Valid(string FullName, string EmailAddress, string Password, string PhoneNumber, string DateCreated)
        {
            //string to store error messages
            string Error = "";
            DateTime DateTemp;

            //Full Name

            if (FullName.Length == 0)
            {
                Error = Error + "Full name cannot be blank : ";
            }

            if (FullName.Length > 50)
            {
                Error = Error + "Full name must be less than 50 characters : ";
            }

            //Email Address

            if (EmailAddress.Length == 0)
                Error += "Email cannot be blank : ";

            if (EmailAddress.Length > 100)
            {
                Error = Error + "Email must be less than 100 characters : ";
            }


            if (!Regex.IsMatch(EmailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Error = Error + "Email address is not valid : ";
            }

            //Password

            if (Password.Length == 0)
            {
                Error = Error + "Password cannot be blank : ";
            }

            if (Password.Length < 6)
            {
                Error = Error + "Password must be at least 6 characters : ";
            }

            if (Password.Length > 20)
            {
                Error = Error + "Password must be less than 20 characters : ";
            }

           
           
            //Phone Number

            if (PhoneNumber.Length == 0)
            {
                Error = Error + "Phone number cannot be blank : ";
            }

            if (PhoneNumber.Length < 10)
            {
                Error = Error + "Phone number must be at least 10 digits : ";
            }

            if (PhoneNumber.Length > 15)
            {
                Error = Error + "Phone number must be less than 15 digits : ";
            }

            //Date Created

            try
            {
                DateTemp = Convert.ToDateTime(DateCreated);

                if (DateTemp > DateTime.Now.Date)
                {
                    Error = Error + "Date cannot be in the future : ";
                }
            }
            catch
            {
                Error = Error + "Date is not valid : ";
            }

            return Error;
        }
        //Method to hide the password
        public string HashPassword(string plainText)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

    }
}
