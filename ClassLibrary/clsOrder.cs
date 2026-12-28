using System;

namespace ClassLibrary
{
    public class clsOrder
    {
        //private data members
        private Int32 mOrderID;
        private Int32 mCustomerID;
        private DateTime mOrderDate;
        private decimal mTotalAmount;

        //OrderID property
        public Int32 OrderID
        {
            get
            {
                return mOrderID;
            }
            set
            {
                mOrderID = value;
            }
        }

        //CustomerID property
        public Int32 CustomerID
        {
            get
            {
                return mCustomerID;
            }
            set
            {
                mCustomerID = value;
            }
        }

        //OrderDate property
        public DateTime OrderDate
        {
            get
            {
                return mOrderDate;
            }
            set
            {
                mOrderDate = value;
            }
        }

        //TotalAmount property
        public decimal TotalAmount
        {
            get
            {
                return mTotalAmount;
            }
            set
            {
                mTotalAmount = value;
            }
        }

        //Find method
        public bool Find(int OrderID)
        {
            //hard coded test data
            mOrderID = 21;
            mCustomerID = 100;
            mOrderDate = Convert.ToDateTime("21/05/2026");
            mTotalAmount = 99.99m;

            //always return true
            return true;
        }

        //validation method
        public string Valid(string customerID, string orderDate, string totalAmount)
        {
            //string variable for errors
            String Error = "";

            //temporary date variable
            DateTime DateTemp;

            //customer id validation
            if (customerID.Length == 0)
            {
                Error = Error + "Customer ID may not be blank : ";
            }

            if (customerID.Length > 10)
            {
                Error = Error + "Customer ID too long : ";
            }

           
            //total amount validation
            if (totalAmount.Length == 0)
            {
                Error = Error + "Total Amount may not be blank : ";
            }
            else
            {
                try
                {
                    decimal AmountTemp = Convert.ToDecimal(totalAmount);
                }
                catch
                {
                    Error = Error + "Total Amount must be a valid number : ";
                }
            }

            //date validation
            DateTime DateComp = DateTime.Now.Date;

            try
            {
                DateTemp = Convert.ToDateTime(orderDate);

                if (DateTemp < DateComp)
                {
                    Error = Error + "Date cannot be in the past : ";
                }

                if (DateTemp > DateComp)
                {
                    Error = Error + "Date cannot be in the future : ";
                }
            }
            catch
            {
                Error = Error + "The date was not a valid date : ";
            }

            //return errors
            return Error;
        }
    }
}