using System;
using System.Collections.Generic;

namespace ClassLibrary
{
    public class clsStockCollection
    {
        //private data member for the list
        List<clsStock> mProductList = new List<clsStock>();
        //private data member for ThisStock
        clsStock mThisStock = new clsStock();

        //constructor for the class
        public clsStockCollection()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.Execute("sproc_tblProducts_SelectAll");
            PopulateArray(DB);
        }

        //public property for the product list
        public List<clsStock> ProductList
        {
            get { return mProductList; }
            set { mProductList = value; }
        }

        //public property for count
        public int Count
        {
            get { return mProductList.Count; }
            set { }
        }

        //public property for ThisStock
        public clsStock ThisStock
        {
            get
            {
                return mThisStock;
            }
            set
            {
                mThisStock = value;
            }
        }

        public int Add()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@ProductName", mThisStock.ProductName);
            DB.AddParameter("@CategoryID", mThisStock.CategoryID);
            DB.AddParameter("@Quantity", mThisStock.Quantity);
            DB.AddParameter("@Price", mThisStock.Price);
            DB.AddParameter("@SupplierID", mThisStock.SupplierID);
            DB.AddParameter("@DateAdded", mThisStock.DateAdded);
            DB.AddParameter("@Active", mThisStock.Active);
            return DB.Execute("sproc_tblProducts_Insert");
        }

        public void Delete()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@ProductID", mThisStock.ProductID);
            DB.Execute("sproc_tblProducts_Delete");
        }

        public void Update()
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@ProductID", mThisStock.ProductID);
            DB.AddParameter("@ProductName", mThisStock.ProductName);
            DB.AddParameter("@CategoryID", mThisStock.CategoryID);
            DB.AddParameter("@Quantity", mThisStock.Quantity);
            DB.AddParameter("@Price", mThisStock.Price);
            DB.AddParameter("@SupplierID", mThisStock.SupplierID);
            DB.AddParameter("@DateAdded", mThisStock.DateAdded);
            DB.AddParameter("@Active", mThisStock.Active);
            DB.Execute("sproc_tblProducts_Update");
        }

        public void ReportByProductName(string productName)
        {
            clsDataConnection DB = new clsDataConnection();
            DB.AddParameter("@ProductName", productName);
            DB.Execute("sproc_tblProducts_FilterByProductName");
            PopulateArray(DB);
        }

        private void PopulateArray(clsDataConnection DB)
        {
            Int32 Index = 0;
            Int32 RecordCount;
            RecordCount = DB.Count;
            mProductList = new List<clsStock>();
            while (Index < RecordCount)
            {
                clsStock AProduct = new clsStock();
                AProduct.Active = Convert.ToBoolean(DB.DataTable.Rows[Index]["Active"]);
                AProduct.ProductID = Convert.ToInt32(DB.DataTable.Rows[Index]["ProductID"]);
                AProduct.ProductName = Convert.ToString(DB.DataTable.Rows[Index]["ProductName"]);
                AProduct.CategoryID = Convert.ToInt32(DB.DataTable.Rows[Index]["CategoryID"]);
                AProduct.Quantity = Convert.ToInt32(DB.DataTable.Rows[Index]["Quantity"]);
                AProduct.Price = Convert.ToDecimal(DB.DataTable.Rows[Index]["Price"]);
                AProduct.SupplierID = Convert.ToInt32(DB.DataTable.Rows[Index]["SupplierID"]);
                AProduct.DateAdded = Convert.ToDateTime(DB.DataTable.Rows[Index]["DateAdded"]);
                mProductList.Add(AProduct);
                Index++;
            }
        }
    }
}