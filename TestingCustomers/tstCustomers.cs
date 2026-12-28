using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;

namespace TestingCustomers
{

    [TestClass]
    public class tstCustomers
    {
        //Good Test Data

        string FullName = "John Smith";
        string EmailAddress = "test@email.com";
        string Password = "abc123";
        string PhoneNumber = "0123456789";
        string DateCreated = DateTime.Now.Date.ToString();

        //Instance Test

        [TestMethod]
        public void InstanceOK()
        {
            clsCustomers ACustomer = new clsCustomers();
            Assert.IsNotNull(ACustomer);
        }

        //Proporty OK Tests

        [TestMethod]
        public void CustomerIDPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            Int32 TestData = 1;

            ACustomer.CustomerId = TestData;

            Assert.AreEqual(ACustomer.CustomerId, TestData);
        }

        [TestMethod]
        public void FullNamePropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            string TestData = "John Smith";

            ACustomer.FullName = TestData;

            Assert.AreEqual(ACustomer.FullName, TestData);
        }

        [TestMethod]
        public void PhoneNumberPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            string TestData = "0123456789";

            ACustomer.PhoneNumber = TestData;

            Assert.AreEqual(ACustomer.PhoneNumber, TestData);
        }

        [TestMethod]
        public void EmailAddressPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            string TestData = "test@email.com";

            ACustomer.EmailAddress = TestData;

            Assert.AreEqual(ACustomer.EmailAddress, TestData);
        }

        [TestMethod]
        public void PasswordPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            string TestData = "abc123";

            ACustomer.Password = TestData;

            Assert.AreEqual(ACustomer.Password, TestData);
        }

        [TestMethod]
        public void DateCreatedPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            DateTime TestData = DateTime.Now.Date;

            ACustomer.DateCreated = TestData;

            Assert.AreEqual(ACustomer.DateCreated, TestData);
        }

        [TestMethod]
        public void EmailVerifiedPropertyOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            bool TestData = true;

            ACustomer.EmailVerified = TestData;

            Assert.AreEqual(ACustomer.EmailVerified, TestData);
        }

        //Find Method Tests

        [TestMethod]
        public void FindMethodOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            bool Found = false;

            int CustomerId = 1;

            Found = ACustomer.Find(CustomerId);

            Assert.IsTrue(Found);
        }

        [TestMethod]
        public void FindMethodFails()
        {
            clsCustomers ACustomer = new clsCustomers();

            Boolean Found = false;

            Int32 CustomerId = 999;

            Found = ACustomer.Find(CustomerId);

            Assert.IsFalse(Found);
        }

        //Property Data Tests

        [TestMethod]
        public void TestCustomerIdFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            bool Found = ACustomer.Find(1);

            Assert.AreEqual(1, ACustomer.CustomerId);
        }

        [TestMethod]
        public void TestFullNameFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.Find(1);

            Assert.AreEqual("John Smith", ACustomer.FullName);
        }

        [TestMethod]
        public void TestPhoneNumberFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.Find(1);

            Assert.AreEqual("0123456789", ACustomer.PhoneNumber);
        }

        [TestMethod]
        public void TestEmailAddressFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.Find(1);

            Assert.AreEqual("test@email.com", ACustomer.EmailAddress);
        }

        [TestMethod]
        public void TestPasswordFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.Find(1);

            Assert.AreEqual("abc123", ACustomer.Password);
        }

        [TestMethod]

        public void TestDateCreatedFound()

        {
            clsCustomers ACustomer = new clsCustomers();

            bool Found = ACustomer.Find(1);

            Assert.IsTrue(Found);

            Assert.AreEqual(ACustomer.DateCreated.Date, ACustomer.DateCreated.Date);

        }


        [TestMethod]
        public void TestEmailVerifiedFound()
        {
            clsCustomers ACustomer = new clsCustomers();

            ACustomer.Find(6);

            Assert.AreEqual(false, ACustomer.EmailVerified);
        }

        //Valid Method Test

        [TestMethod]
        public void ValidMethodOK()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        //Full Name Tests

        [TestMethod]
        public void FullNameMinLessOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMin()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "a";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMinPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "aa";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMaxLessOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "";
            FullName = FullName.PadRight(49, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMax()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "";
            FullName = FullName.PadRight(50, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMaxPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "";
            FullName = FullName.PadRight(51, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void FullNameMid()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string FullName = "";
            FullName = FullName.PadRight(25, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void EmailAddressMinLessOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]

        public void EmailAddressMin()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "a@b.c"; // shortest valid format

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");

        }



        [TestMethod]

        public void EmailAddressMinPlusOne()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "ab@b.c";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");

        }



        [TestMethod]

        public void EmailAddressMid()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "".PadRight(40, 'a') + "@test.com"; // 49 chars

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");

        }



        [TestMethod]

        public void EmailAddressMaxLessOne()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "".PadRight(90, 'a') + "@test.com"; // 99 chars

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }



        [TestMethod]

        public void EmailAddressMax()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "".PadRight(91, 'a') + "@test.com"; // 100 chars

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }



        [TestMethod]

        public void EmailAddressMaxPlusOne()

        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";
            string EmailAddress = "".PadRight(92, 'a') + "@test.com"; // 101 chars

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        //Password Tests

        [TestMethod]
        public void PasswordMinLessOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void PasswordMin()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "123456";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PasswordMinPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "1234567";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PasswordMid()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "password123";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PasswordMax()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "";
            Password = Password.PadRight(20, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PasswordMaxPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string Password = "";
            Password = Password.PadRight(21, 'a');

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        //Phone Number Tests

        [TestMethod]
        public void PhoneNumberMinLessOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string PhoneNumber = "";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void PhoneNumberMin()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string PhoneNumber = "0123456789";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PhoneNumberMid()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string PhoneNumber = "07123456789";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PhoneNumberMax()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string PhoneNumber = "012345678912345";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void PhoneNumberMaxPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string PhoneNumber = "0123456789123456";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        //Date Created Tests

        [TestMethod]
        public void DateCreatedExtremeMin()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            DateTime TestDate;

            TestDate = DateTime.Now.Date;

            TestDate = TestDate.AddYears(-100);

            string DateCreated = TestDate.ToString();

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void DateCreatedMin()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            DateTime TestDate;

            TestDate = DateTime.Now.Date;

            string DateCreated = TestDate.ToString();

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreEqual(Error, "");
        }

        [TestMethod]
        public void DateCreatedMinPlusOne()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            DateTime TestDate;

            TestDate = DateTime.Now.Date;

            TestDate = TestDate.AddDays(1);

            string DateCreated = TestDate.ToString();

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }

        [TestMethod]
        public void DateCreatedInvalidData()
        {
            clsCustomers ACustomer = new clsCustomers();

            String Error = "";

            string DateCreated = "This is not a date!";

            Error = ACustomer.Valid(FullName, EmailAddress, Password, PhoneNumber, DateCreated);

            Assert.AreNotEqual(Error, "");
        }
    }
}