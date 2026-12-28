using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary;

namespace TestingOrders
{
    [TestClass]
    public class tstOrdersUser
    {
        [TestMethod]
        public void InstanceOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            Assert.IsNotNull(AnUser);
        }

        [TestMethod]
        public void UserIDPropertyOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            Int32 TestData = 1;

            AnUser.UserID = TestData;

            Assert.AreEqual(AnUser.UserID, TestData);
        }

        [TestMethod]
        public void UserNamePropertyOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            string TestData = "Mahmud";

            AnUser.UserName = TestData;

            Assert.AreEqual(AnUser.UserName, TestData);
        }

        [TestMethod]
        public void PasswordPropertyOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            string TestData = "password123";

            AnUser.Password = TestData;

            Assert.AreEqual(AnUser.Password, TestData);
        }

        [TestMethod]
        public void DepartmentPropertyOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            string TestData = "Orders";

            AnUser.Department = TestData;

            Assert.AreEqual(AnUser.Department, TestData);
        }

        [TestMethod]
        public void FindUserMethodOK()
        {
            clsOrdersUser AnUser = new clsOrdersUser();

            Boolean Found = false;

            string UserName = "Mahmud";
            string Password = "Password3";

            Found = AnUser.FindUser(UserName, Password);

            Assert.IsTrue(Found);
        }
    }
}