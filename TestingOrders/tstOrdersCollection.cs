using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;

namespace TestingOrders
{
    [TestClass]
    public class tstOrdersCollection
    {
        [TestMethod]
        public void InstanceOK()
        {
            clsOrdersCollection AllOrders = new clsOrdersCollection();
            Assert.IsNotNull(AllOrders);
        }

        [TestMethod]
        public void ThisOrderPropertyOK()
        {
            clsOrdersCollection AllOrders = new clsOrdersCollection();
            clsOrder TestOrder = new clsOrder();

            TestOrder.OrderID = 1;
            TestOrder.CustomerID = 1;
            TestOrder.OrderDate = DateTime.Now.Date;
            TestOrder.TotalAmount = 65.00m;

            AllOrders.ThisOrder = TestOrder;

            Assert.AreEqual(AllOrders.ThisOrder, TestOrder);
        }

        [TestMethod]
        public void AddMethodOK()
        {
            clsOrdersCollection AllOrders = new clsOrdersCollection();
            clsOrder TestItem = new clsOrder();

            Int32 PrimaryKey = 0;

            TestItem.CustomerID = 1;
            TestItem.OrderDate = DateTime.Now.Date;
            TestItem.TotalAmount = 55.55m;

            AllOrders.ThisOrder = TestItem;

            PrimaryKey = AllOrders.Add();

            TestItem.OrderID = PrimaryKey;

            Assert.AreNotEqual(PrimaryKey, 0);
        }
    }
}