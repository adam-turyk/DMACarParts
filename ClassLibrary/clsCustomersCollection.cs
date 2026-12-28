
using System;

using System.Collections.Generic;

using System.Data;




namespace ClassLibrary

{

    public class clsCustomersCollection

    {

        // private data member for the customer list

        private List<clsCustomers> mCustomerList = new List<clsCustomers>();



        // private data member for ThisCustomer

        private clsCustomers mThisCustomer = new clsCustomers();



        // constructor

        public clsCustomersCollection()

        {

            clsDataConnection DB = new clsDataConnection();

            DB.Execute("sproc_tblCustomers_SelectAll");

            PopulateArray(DB);

        }



        // CustomerList property

        public List<clsCustomers> CustomerList

        {

            get

            {

                return mCustomerList;

            }

            set

            {

                mCustomerList = value;

            }

        }



        // Count property

        public int Count

        {

            get

            {

                return mCustomerList.Count;

            }

        }



        // ThisCustomer property

        public clsCustomers ThisCustomer

        {

            get

            {

                return mThisCustomer;

            }

            set

            {

                mThisCustomer = value;

            }

        }



        // Find method

        public bool Find(int CustomerId)

        {
            clsDataConnection DB = new clsDataConnection();


            DB.AddParameter("@CustomerId", CustomerId);

            DB.Execute("sproc_tblCustomers_FilterByCustomerId");



            if (DB.Count == 1)

            {

                mThisCustomer = new clsCustomers();

                mThisCustomer.CustomerId = Convert.ToInt32(DB.DataTable.Rows[0]["CustomerID"]);
                mThisCustomer.FullName = Convert.ToString(DB.DataTable.Rows[0]["FullName"]);
                mThisCustomer.EmailAddress = Convert.ToString(DB.DataTable.Rows[0]["EmailAddress"]);
                mThisCustomer.Password = Convert.ToString(DB.DataTable.Rows[0]["Password"]);
                mThisCustomer.PhoneNumber = Convert.ToString(DB.DataTable.Rows[0]["PhoneNumber"]);
                mThisCustomer.DateCreated = Convert.ToDateTime(DB.DataTable.Rows[0]["DateCreated"]);
                mThisCustomer.EmailVerified = Convert.ToBoolean(DB.DataTable.Rows[0]["EmailVerified"]);



                return true;

            }



            return false;

        }



        // Add method

        public int Add()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@FullName", mThisCustomer.FullName);
            DB.AddParameter("@EmailAddress", mThisCustomer.EmailAddress);
            DB.AddParameter("@Password", mThisCustomer.HashPassword(mThisCustomer.Password));
            DB.AddParameter("@PhoneNumber", mThisCustomer.PhoneNumber);
            DB.AddParameter("@DateCreated", mThisCustomer.DateCreated);
            DB.AddParameter("@EmailVerified", mThisCustomer.EmailVerified);
            return DB.Execute("sproc_tblCustomers_Insert");
        }


        // Populate Array method

        void PopulateArray(clsDataConnection DB)

        {

            Int32 Index = 0;

            Int32 RecordCount = DB.Count;


            mCustomerList = new List<clsCustomers>();


            while (Index < RecordCount)

            {
                clsCustomers ACustomer = new clsCustomers();

                ACustomer.CustomerId = Convert.ToInt32(DB.DataTable.Rows[Index]["CustomerID"]);
                ACustomer.FullName = Convert.ToString(DB.DataTable.Rows[Index]["FullName"]);
                ACustomer.EmailAddress = Convert.ToString(DB.DataTable.Rows[Index]["EmailAddress"]);
                ACustomer.Password = Convert.ToString(DB.DataTable.Rows[Index]["Password"]);
                ACustomer.PhoneNumber = Convert.ToString(DB.DataTable.Rows[Index]["PhoneNumber"]);
                ACustomer.DateCreated = Convert.ToDateTime(DB.DataTable.Rows[Index]["DateCreated"]);
                ACustomer.EmailVerified = Convert.ToBoolean(DB.DataTable.Rows[Index]["EmailVerified"]);


                mCustomerList.Add(ACustomer);


                Index++;

            }

        }

        public void Update()

        {
            clsDataConnection DB = new clsDataConnection();


            DB.AddParameter("@CustomerId", mThisCustomer.CustomerId);
            DB.AddParameter("@FullName", mThisCustomer.FullName);
            DB.AddParameter("@EmailAddress", mThisCustomer.EmailAddress);
            DB.AddParameter("@Password", mThisCustomer.HashPassword(mThisCustomer.Password));
            DB.AddParameter("@PhoneNumber", mThisCustomer.PhoneNumber);
            DB.AddParameter("@DateCreated", mThisCustomer.DateCreated);
            DB.AddParameter("@EmailVerified", mThisCustomer.EmailVerified);

            DB.Execute("sproc_tblCustomers_Update");

        }

        public void Delete()

        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@CustomerId", mThisCustomer.CustomerId);

            DB.Execute("sproc_tblCustomers_Delete");

        }

        public void ReportByEmail(string EmailAddress)

        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@EmailAddress", EmailAddress);

            DB.Execute("sproc_tblCustomers_FilterByEmail");

            PopulateArray(DB);

        }
    }

}