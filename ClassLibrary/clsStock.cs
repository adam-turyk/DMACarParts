using System;

namespace ClassLibrary
{
    public class clsStock
    {
        //private data member for the active property
        private Boolean mActive;
        //active public property
        public bool Active
        {
            get
            {
                //this line of code sends data out of the property
                return mActive;
            }
            set
            {
                //this line of code allows data into the property
                mActive = value;
            }
        }

        //private data member for the date added property
        private DateTime mDateAdded;
        //dateAdded public property
        public DateTime DateAdded
        {
            get
            {
                return mDateAdded;
            }
            set
            {
                mDateAdded = value;
            }
        }

        //private data member for the product id property
        private Int32 mProductID;
        //productID public property
        public int ProductID
        {
            get
            {
                return mProductID;
            }
            set
            {
                mProductID = value;
            }
        }

        //private data member for the product name property
        private string mProductName;
        //productName public property
        public string ProductName
        {
            get
            {
                return mProductName;
            }
            set
            {
                mProductName = value;
            }
        }

        //private data member for the category id property
        private Int32 mCategoryID;
        //categoryID public property
        public int CategoryID
        {
            get
            {
                return mCategoryID;
            }
            set
            {
                mCategoryID = value;
            }
        }

        //private data member for the quantity property
        private Int32 mQuantity;
        //quantity public property
        public int Quantity
        {
            get
            {
                return mQuantity;
            }
            set
            {
                mQuantity = value;
            }
        }

        //private data member for the price property
        private decimal mPrice;
        //price public property
        public decimal Price
        {
            get
            {
                return mPrice;
            }
            set
            {
                mPrice = value;
            }
        }

        //private data member for the supplier id property
        private Int32 mSupplierID;
        //supplierID public property
        public int SupplierID
        {
            get
            {
                return mSupplierID;
            }
            set
            {
                mSupplierID = value;
            }
        }

        /****** FIND METHOD ******/
        public bool Find(int ProductID)
        {
            //create an instance of the data connection
            clsDataConnection DB = new clsDataConnection();
            //add the parameter for the product id to search for
            DB.AddParameter("@ProductID", ProductID);
            //execute the stored procedure
            DB.Execute("sproc_tblProducts_FilterByProductID");
            //if one record is found (there should be either one or zero)
            if (DB.Count == 1)
            {
                //copy the data from the database to the private data members
                mProductID = Convert.ToInt32(DB.DataTable.Rows[0]["ProductID"]);
                mProductName = Convert.ToString(DB.DataTable.Rows[0]["ProductName"]);
                mCategoryID = Convert.ToInt32(DB.DataTable.Rows[0]["CategoryID"]);
                mQuantity = Convert.ToInt32(DB.DataTable.Rows[0]["Quantity"]);
                mPrice = Convert.ToDecimal(DB.DataTable.Rows[0]["Price"]);
                mSupplierID = Convert.ToInt32(DB.DataTable.Rows[0]["SupplierID"]);
                mDateAdded = Convert.ToDateTime(DB.DataTable.Rows[0]["DateAdded"]);
                mActive = Convert.ToBoolean(DB.DataTable.Rows[0]["Active"]);
                //return that everything worked OK
                return true;
            }
            //if no record was found
            else
            {
                return false;
            }
        }

        /****** VALID METHOD ******/
        public string Valid(string productName, string categoryID, string quantity,
                            string price, string supplierID, string dateAdded)
        {
            //create a string variable to store the error
            String Error = "";

            //create a temporary variable to store date values
            DateTime DateTemp;

            //store today's date for comparison
            DateTime DateComp = DateTime.Now.Date;

            // ── ProductName ──────────────────────────────────────
            //if the product name is blank
            if (productName.Length == 0)
            {
                Error = Error + "The product name may not be blank : ";
            }
            //if the product name is too long
            if (productName.Length > 100)
            {
                Error = Error + "The product name must be less than 100 characters : ";
            }

            // ── DateAdded ────────────────────────────────────────
            try
            {
                //copy the dateAdded value to the DateTemp variable
                DateTemp = Convert.ToDateTime(dateAdded);
                //check if the date is in the past
                if (DateTemp < DateComp)
                {
                    Error = Error + "The date cannot be in the past : ";
                }
                //check if the date is in the future
                if (DateTemp > DateComp)
                {
                    Error = Error + "The date cannot be in the future : ";
                }
            }
            catch
            {
                Error = Error + "The date was not a valid date : ";
            }

            // ── Quantity ─────────────────────────────────────────
            try
            {
                Int32 QuantityTemp = Convert.ToInt32(quantity);
                //quantity must be at least 1
                if (QuantityTemp < 1)
                {
                    Error = Error + "The quantity must be greater than 0 : ";
                }
            }
            catch
            {
                Error = Error + "The quantity was not a valid number : ";
            }

            // ── Price ────────────────────────────────────────────
            try
            {
                Decimal PriceTemp = Convert.ToDecimal(price);
                //price must be greater than 0
                if (PriceTemp <= 0)
                {
                    Error = Error + "The price must be greater than 0 : ";
                }
            }
            catch
            {
                Error = Error + "The price was not a valid number : ";
            }

            //return any error messages
            return Error;
        }
    }
}