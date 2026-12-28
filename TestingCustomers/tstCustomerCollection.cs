using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;
using System.Collections.Generic;

namespace TestingCustomers
{
    [TestClass]
    public class tstCustomersCollection
    {
        // Instance Test
        [TestMethod]
        public void InstanceOK()
        {
            clsCustomersCollection AllCustomers = new clsCustomersCollection();
            Assert.IsNotNull(AllCustomers);
        }

        // CustomerList Property OK
        [TestMethod]
        public void CustomerListOK()
        {
            clsCustomersCollection AllCustomers = new clsCustomersCollection();

            List<clsCustomers> TestList = new List<clsCustomers>();

            clsCustomers TestItem = new clsCustomers();

            TestItem.CustomerId = 1;
            TestItem.FullName = "Test Name";
            TestItem.EmailAddress = "test@test.com";
            TestItem.Password = "abc123";
            TestItem.PhoneNumber = "0123456789";
            TestItem.DateCreated = DateTime.Now.Date;
            TestItem.EmailVerified = true;

            TestList.Add(TestItem);

            AllCustomers.CustomerList = TestList;

            Assert.AreEqual(AllCustomers.CustomerList.Count, TestList.Count);
        }

        // Count Property OK
        [TestMethod]
        public void CountPropertyOK()
        {
            clsCustomersCollection AllCustomers = new clsCustomersCollection();

            List<clsCustomers> TestList = new List<clsCustomers>();

            clsCustomers TestItem = new clsCustomers();

            TestItem.CustomerId = 1;

            TestList.Add(TestItem);

            AllCustomers.CustomerList = TestList;

            Assert.AreEqual(AllCustomers.Count, TestList.Count);
        }

        // Find Method OK
        [TestMethod]
        public void FindMethodOK()
        {
            clsCustomersCollection AllCustomers = new clsCustomersCollection();

            bool Found = AllCustomers.Find(1);

            Assert.IsTrue(Found);
        }

        // This Customer OK
        [TestMethod]
        public void ThisCustomerOK()
        {
            clsCustomersCollection AllCustomers = new clsCustomersCollection();

            AllCustomers.Find(1);

            Assert.AreEqual(AllCustomers.ThisCustomer.CustomerId, 1);
        }


        [TestMethod]

        public void UpdateMethodOK()

        {

            // create the class

            clsCustomersCollection Customers = new clsCustomersCollection();


            // create a test item

            clsCustomers TestItem = new clsCustomers();


            // set properties 

            TestItem.FullName = "Updated Name";
            TestItem.EmailAddress = "updated@email.com";
            TestItem.Password = "newpass123";
            TestItem.PhoneNumber = "1111111111";
            TestItem.DateCreated = DateTime.Now.Date;
            TestItem.EmailVerified = true;


            // assign primary key of record you know exists

            TestItem.CustomerId = 2;


            // set ThisCustomer

            Customers.ThisCustomer = TestItem;



            // call update method

            Customers.Update();



            // find record again

            Customers.ThisCustomer.Find(2);

            // check values 

            Assert.AreEqual(Customers.ThisCustomer.FullName, "Updated Name");

        }

        [TestMethod]

        public void DeleteMethodOK()

        {

            // create instance of collection

            clsCustomersCollection AllCustomers = new clsCustomersCollection();


            // create test item

            clsCustomers TestItem = new clsCustomers();


            // variable to store primary key

            Int32 PrimaryKey = 0;

            // set properties

            TestItem.FullName = "Delete Test";
            TestItem.EmailAddress = "delete@test.com";
            TestItem.Password = "delete123";
            TestItem.PhoneNumber = "0123456789";
            TestItem.DateCreated = DateTime.Now.Date;
            TestItem.EmailVerified = false;


            // set ThisCustomer

            AllCustomers.ThisCustomer = TestItem;

            // add the record

            PrimaryKey = AllCustomers.Add();

            // find the record

            TestItem.CustomerId = PrimaryKey;

            AllCustomers.ThisCustomer.Find(PrimaryKey);


            // delete the record

            AllCustomers.Delete();


            // try to find again

            Boolean Found = AllCustomers.ThisCustomer.Find(PrimaryKey);

            // should not be found

            Assert.IsFalse(Found);

        }

        [TestMethod]

        //cheks if report by email method returns a list
        public void ReportByEmailMethodOK()

        { 
            clsCustomersCollection AllCustomers = new clsCustomersCollection();

            AllCustomers.ReportByEmail("");

            Assert.IsNotNull(AllCustomers.CustomerList);

        }

        [TestMethod]

        public void ReportByEmailBlankReturnsAll()

        {

            clsCustomersCollection AllCustomers = new clsCustomersCollection();
            clsCustomersCollection FilteredCustomers = new clsCustomersCollection();

            FilteredCustomers.ReportByEmail("");

            Assert.AreEqual(AllCustomers.Count, FilteredCustomers.Count);

        }
    }
}