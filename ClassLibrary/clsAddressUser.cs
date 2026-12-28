using System;

namespace ClassLibrary

{

    public class clsAddressUser

    {

        // private data members

        private Int32 mUserID;

        private string mUserName;

        private string mPassword;

        private string mDepartment;



        // UserID property

        public int UserID

        {

            get

            {

                return mUserID;

            }

            set

            {

                mUserID = value;

            }

        }



        // UserName property

        public string UserName

        {

            get

            {

                return mUserName;

            }

            set

            {

                mUserName = value;

            }

        }



        // Password property

        public string Password

        {

            get

            {

                return mPassword;

            }

            set

            {

                mPassword = value;

            }

        }


        // Department property

        public string Department

        {

            get

            {

                return mDepartment;

            }

            set

            {

                mDepartment = value;

            }

        }



        // FindUser method (login check)

        public bool FindUser(string UserName, string Password)

        {

            clsDataConnection DB = new clsDataConnection();

            DB.AddParameter("@UserName", UserName);
            DB.AddParameter("@Password", Password);

            DB.Execute("sproc_tblUsers_FindUserNamePW");


            if (DB.Count == 1)

            {

                mUserID = Convert.ToInt32(DB.DataTable.Rows[0]["UserID"]);
                mUserName = Convert.ToString(DB.DataTable.Rows[0]["UserName"]);
                mPassword = Convert.ToString(DB.DataTable.Rows[0]["Password"]);
                mDepartment = Convert.ToString(DB.DataTable.Rows[0]["Department"]);

                return true;

            }

            else

            {

                return false;

            }

        }

    }

}