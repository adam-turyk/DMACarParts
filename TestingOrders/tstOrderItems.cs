using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;

namespace TestingOrders
{
    [TestClass]
    public class tstOrderItems
    {
        [TestMethod]
        public void OrderItemIDPropertyOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();
            int TestData = 1;
            AnOrderItem.OrderItemID = TestData;
            Assert.AreEqual(AnOrderItem.OrderItemID, TestData);
        }

        [TestMethod]
        public void OrderIDPropertyOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();
            int TestData = 1;
            AnOrderItem.OrderID = TestData;
            Assert.AreEqual(AnOrderItem.OrderID, TestData);
        }

        [TestMethod]
        public void ProductIDPropertyOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();
            int TestData = 1;
            AnOrderItem.ProductID = TestData;
            Assert.AreEqual(AnOrderItem.ProductID, TestData);
        }

        [TestMethod]
        public void QuantityPropertyOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();
            int TestData = 2;
            AnOrderItem.Quantity = TestData;
            Assert.AreEqual(AnOrderItem.Quantity, TestData);
        }

        [TestMethod]
        public void PricePropertyOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();
            decimal TestData = 49.99m;
            AnOrderItem.Price = TestData;
            Assert.AreEqual(AnOrderItem.Price, TestData);
        }
        [TestMethod]
        public void InstanceOK()
        {
            clsOrderItems AnOrderItem = new clsOrderItems();

            Assert.IsNotNull(AnOrderItem);
        }
    }
}