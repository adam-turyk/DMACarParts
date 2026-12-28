using ClassLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Testing3
{
    [TestClass]
    public class tstStock
    {
        // =====================================================================
        // Class-level good test data — available to ALL tests below
        // =====================================================================
        string ProductName = "Brake Pads";
        string CategoryID = "1";
        string Quantity = "50";
        string Price = "29.99";
        string SupplierID = "1";
        string DateAdded = DateTime.Now.Date.ToString();

        /******************INSTANCE TEST******************/
        [TestMethod]
        public void InstanceOK()
        {
            clsStock AStock = new clsStock();
            Assert.IsNotNull(AStock);
        }

        /******************PROPERTY OK TESTS******************/
        [TestMethod]
        public void ActivePropertyOK()
        {
            clsStock AStock = new clsStock();
            Boolean TestData = true;
            AStock.Active = TestData;
            Assert.AreEqual(AStock.Active, TestData);
        }

        [TestMethod]
        public void DateAddedPropertyOK()
        {
            clsStock AStock = new clsStock();
            DateTime TestData = DateTime.Now.Date;
            AStock.DateAdded = TestData;
            Assert.AreEqual(AStock.DateAdded, TestData);
        }

        [TestMethod]
        public void ProductIDPropertyOK()
        {
            clsStock AStock = new clsStock();
            Int32 TestData = 1;
            AStock.ProductID = TestData;
            Assert.AreEqual(AStock.ProductID, TestData);
        }

        [TestMethod]
        public void ProductNamePropertyOK()
        {
            clsStock AStock = new clsStock();
            string TestData = "Brake Pads";
            AStock.ProductName = TestData;
            Assert.AreEqual(AStock.ProductName, TestData);
        }

        [TestMethod]
        public void CategoryIDPropertyOK()
        {
            clsStock AStock = new clsStock();
            Int32 TestData = 1;
            AStock.CategoryID = TestData;
            Assert.AreEqual(AStock.CategoryID, TestData);
        }

        [TestMethod]
        public void QuantityPropertyOK()
        {
            clsStock AStock = new clsStock();
            Int32 TestData = 50;
            AStock.Quantity = TestData;
            Assert.AreEqual(AStock.Quantity, TestData);
        }

        [TestMethod]
        public void PricePropertyOK()
        {
            clsStock AStock = new clsStock();
            decimal TestData = 29.99m;
            AStock.Price = TestData;
            Assert.AreEqual(AStock.Price, TestData);
        }

        [TestMethod]
        public void SupplierIDPropertyOK()
        {
            clsStock AStock = new clsStock();
            Int32 TestData = 1;
            AStock.SupplierID = TestData;
            Assert.AreEqual(AStock.SupplierID, TestData);
        }

        /******************FIND METHOD TEST******************/
        [TestMethod]
        public void FindMethodOK()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            Assert.IsTrue(Found);
        }

        /******************PROPERTY DATA TESTS******************/
        [TestMethod]
        public void TestProductIDFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.ProductID != 1)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestProductNameFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.ProductName != "Brake Pads")
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestCategoryIDFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.CategoryID != 1)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestQuantityFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.Quantity != 50)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestPriceFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.Price != 29.99m)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestSupplierIDFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.SupplierID != 1)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestDateAddedFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.DateAdded != Convert.ToDateTime("21/05/2026"))
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        [TestMethod]
        public void TestActiveFound()
        {
            clsStock AStock = new clsStock();
            Boolean Found = false;
            Boolean OK = true;
            Int32 ProductID = 1;
            Found = AStock.Find(ProductID);
            if (AStock.Active != true)
            {
                OK = false;
            }
            Assert.IsTrue(OK);
        }

        // =====================================================================
        // VALID METHOD TESTS (Practical 10)
        // =====================================================================

        [TestMethod]
        public void ValidMethodOK()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        // ── ProductName tests ─────────────────────────────────────────────────

        [TestMethod]
        public void ProductNameMinLessOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = ""; // blank — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMin()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "a"; // 1 char — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMinPlusOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "aa"; // 2 chars — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMaxLessOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "";
            ProductName = ProductName.PadRight(99, 'a'); // 99 chars — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMax()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "";
            ProductName = ProductName.PadRight(100, 'a'); // 100 chars — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMaxPlusOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "";
            ProductName = ProductName.PadRight(101, 'a'); // 101 chars — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameMid()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "";
            ProductName = ProductName.PadRight(50, 'a'); // 50 chars — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void ProductNameExtremeMax()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string ProductName = "";
            ProductName = ProductName.PadRight(500, 'a'); // 500 chars — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        // ── DateAdded tests ───────────────────────────────────────────────────

        [TestMethod]
        public void DateAddedExtremeMin()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            DateTime TestDate;
            TestDate = DateTime.Now.Date;
            TestDate = TestDate.AddYears(-100); // 100 years ago — should FAIL
            string DateAdded = TestDate.ToString();
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void DateAddedMinLessOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            DateTime TestDate;
            TestDate = DateTime.Now.Date;
            TestDate = TestDate.AddDays(-1); // yesterday — should FAIL
            string DateAdded = TestDate.ToString();
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void DateAddedMin()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            DateTime TestDate;
            TestDate = DateTime.Now.Date; // today — should PASS
            string DateAdded = TestDate.ToString();
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void DateAddedMinPlusOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            DateTime TestDate;
            TestDate = DateTime.Now.Date;
            TestDate = TestDate.AddDays(1); // tomorrow — should FAIL
            string DateAdded = TestDate.ToString();
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void DateAddedExtremeMax()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            DateTime TestDate;
            TestDate = DateTime.Now.Date;
            TestDate = TestDate.AddYears(100); // 100 years ahead — should FAIL
            string DateAdded = TestDate.ToString();
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void DateAddedInvalidData()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string DateAdded = "this is not a date!"; // invalid — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        // ── Quantity tests ────────────────────────────────────────────────────

        [TestMethod]
        public void QuantityMinLessOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Quantity = "0"; // 0 — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void QuantityMin()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Quantity = "1"; // min valid — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void QuantityMinPlusOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Quantity = "2"; // should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void QuantityMid()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Quantity = "500"; // should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void QuantityInvalidData()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Quantity = "this is not a number!"; // invalid — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        // ── Price tests ───────────────────────────────────────────────────────

        [TestMethod]
        public void PriceMinLessOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Price = "0"; // 0 — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void PriceMin()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Price = "0.01"; // min valid — should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PriceMinPlusOne()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Price = "0.02"; // should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PriceMid()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Price = "29.99"; // should PASS
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PriceInvalidData()
        {
            clsStock AStock = new clsStock();
            String Error = "";
            string Price = "this is not a price!"; // invalid — should FAIL
            Error = AStock.Valid(ProductName, CategoryID, Quantity, Price, SupplierID, DateAdded);
            Assert.AreNotEqual(Error, "");
        }
    }
}