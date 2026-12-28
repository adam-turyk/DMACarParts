using System;
using System.Collections.Generic;

namespace ClassLibrary
{
    public class clsOrdersCollection
    {
        List<clsOrder> mOrdersList = new List<clsOrder>();
        private clsOrder mThisOrder = new clsOrder();

        public List<clsOrder> OrdersList
        {
            get { return mOrdersList; }
            set { mOrdersList = value; }
        }

        public int Count
        {
            get { return mOrdersList.Count; }
            set { }
        }

        public clsOrder ThisOrder
        {
            get { return mThisOrder; }
            set { mThisOrder = value; }
        }

        public Int32 Add()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@CustomerID", mThisOrder.CustomerID);
            DB.AddParameter("@OrderDate", mThisOrder.OrderDate);
            DB.AddParameter("@TotalAmount", mThisOrder.TotalAmount);

            return DB.Execute("sproc_tblOrders_Insert");
        }
        public void Update()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@OrderID", mThisOrder.OrderID);
            DB.AddParameter("@CustomerID", mThisOrder.CustomerID);
            DB.AddParameter("@OrderDate", mThisOrder.OrderDate);
            DB.AddParameter("@TotalAmount", mThisOrder.TotalAmount);

            DB.Execute("sproc_tblOrders_Update");
        }
        public void Delete()
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@OrderID", mThisOrder.OrderID);

            DB.Execute("sproc_tblOrders_Delete");
        }

        public void ReportByCustomerID(string CustomerID)
        {
            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@CustomerID", CustomerID);

            DB.Execute("sproc_tblOrders_FilterByCustomerID");

            mOrdersList = new List<clsOrder>();

            Int32 Index = 0;
            Int32 RecordCount = DB.Count;

            while (Index < RecordCount)
            {
                clsOrder AnOrder = new clsOrder();

                AnOrder.OrderID = Convert.ToInt32(DB.DataTable.Rows[Index]["OrderID"]);
                AnOrder.CustomerID = Convert.ToInt32(DB.DataTable.Rows[Index]["CustomerID"]);
                AnOrder.OrderDate = Convert.ToDateTime(DB.DataTable.Rows[Index]["OrderDate"]);
                AnOrder.TotalAmount = Convert.ToDecimal(DB.DataTable.Rows[Index]["TotalAmount"]);

                mOrdersList.Add(AnOrder);

                Index++;
            }
        }
    }
}