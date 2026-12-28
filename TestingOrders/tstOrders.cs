using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;

namespace TestingOrders
{
    [TestClass]
    public class tstOrders
    {
        string CustomerID = "1";
        string OrderDate = DateTime.Now.Date.ToShortDateString();
        string TotalAmount = "99.99";

        [TestMethod]
        public void OrderIDPropertyOK()
        {
            clsOrder AnOrder = new clsOrder();
            int TestData = 1;
            AnOrder.OrderID = TestData;
            Assert.AreEqual(AnOrder.OrderID, TestData);
        }

        [TestMethod]
        public void CustomerIDPropertyOK()
        {
            clsOrder AnOrder = new clsOrder();
            int TestData = 1;
            AnOrder.CustomerID = TestData;
            Assert.AreEqual(AnOrder.CustomerID, TestData);
        }

        [TestMethod]
        public void OrderDatePropertyOK()
        {
            clsOrder AnOrder = new clsOrder();
            DateTime TestData = DateTime.Now.Date;
            AnOrder.OrderDate = TestData;
            Assert.AreEqual(AnOrder.OrderDate, TestData);
        }

        [TestMethod]
        public void TotalAmountPropertyOK()
        {
            clsOrder AnOrder = new clsOrder();
            decimal TestData = 99.99m;
            AnOrder.TotalAmount = TestData;
            Assert.AreEqual(AnOrder.TotalAmount, TestData);
        }

        [TestMethod]
        public void InstanceOK()
        {
            clsOrder AnOrder = new clsOrder();
            Assert.IsNotNull(AnOrder);
        }

        [TestMethod]
        public void FindMethodOK()
        {
            clsOrder AnOrder = new clsOrder();
            Boolean Found = AnOrder.Find(21);
            Assert.IsTrue(Found);
        }

        [TestMethod]
        public void TestOrderIDFound()
        {
            clsOrder AnOrder = new clsOrder();
            AnOrder.Find(21);
            Assert.AreEqual(AnOrder.OrderID, 21);
        }

        [TestMethod]
        public void TestCustomerIDFound()
        {
            clsOrder AnOrder = new clsOrder();
            AnOrder.Find(21);
            Assert.AreEqual(AnOrder.CustomerID, 100);
        }

        [TestMethod]
        public void TestOrderDateFound()
        {
            clsOrder AnOrder = new clsOrder();
            AnOrder.Find(21);
            Assert.AreEqual(AnOrder.OrderDate, Convert.ToDateTime("21/05/2026"));
        }

        [TestMethod]
        public void TestTotalAmountFound()
        {
            clsOrder AnOrder = new clsOrder();
            AnOrder.Find(21);
            Assert.AreEqual(AnOrder.TotalAmount, 99.99m);
        }

        [TestMethod]
        public void ValidMethodOK()
        {
            clsOrder AnOrder = new clsOrder();
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void CustomerIDMinLessOne()
        {
            clsOrder AnOrder = new clsOrder();
            string CustomerID = "";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void CustomerIDMin()
        {
            clsOrder AnOrder = new clsOrder();
            string CustomerID = "1";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void CustomerIDMaxPlusOne()
        {
            clsOrder AnOrder = new clsOrder();
            string CustomerID = "12345678901";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void OrderDateExtremeMin()
        {
            clsOrder AnOrder = new clsOrder();
            DateTime TestDate = DateTime.Now.Date.AddYears(-100);
            string OrderDate = TestDate.ToString();
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void OrderDateMin()
        {
            clsOrder AnOrder = new clsOrder();
            string OrderDate = DateTime.Now.Date.ToString();
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void OrderDateMinPlusOne()
        {
            clsOrder AnOrder = new clsOrder();
            DateTime TestDate = DateTime.Now.Date.AddDays(1);
            string OrderDate = TestDate.ToString();
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void OrderDateInvalidData()
        {
            clsOrder AnOrder = new clsOrder();
            string OrderDate = "this is not a date";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void TotalAmountMinLessOne()
        {
            clsOrder AnOrder = new clsOrder();
            string TotalAmount = "";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void TotalAmountMin()
        {
            clsOrder AnOrder = new clsOrder();
            string TotalAmount = "0";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void TotalAmountInvalidData()
        {
            clsOrder AnOrder = new clsOrder();
            string TotalAmount = "not money";
            String Error = AnOrder.Valid(CustomerID, OrderDate, TotalAmount);
            Assert.AreNotEqual(Error, "");
        }
    }
}