using System;
using System.Linq;

namespace ClassLibrary
{
    public class clsValidation
    {
        public clsValidation()
        {

        }

        public string Valid(string fullName, string email, string password, string phoneNumber, string dateCreated)
        {
            string error = "";

            // Name validation: not blank, at least 2 characters, no more than 50 characters

            if (fullName.Length == 0)
            {
                error += "Full name cannot be blank\n";
            }
            else if (fullName.Length < 2)
            {
                error += "Full name must be at least 2 characters\n";
            }
            else if (fullName.Length > 50)
            {
                error += "Full name cannot exceed 50 characters\n";
            }


            // Email validation: not blank, must contain @ and .

            if (email.Length == 0)
            {
                error += "Email cannot be blank\n";
            }
            else if (!email.Contains("@") || !email.Contains("."))
            {
                error += "Email must be a valid format (must contain @ and .)\n";
            }


            // Password validation: not blank, at least 6 characters

            if (password.Length == 0)
            {
                error += "Password cannot be blank\n";
            }
            else if (password.Length < 6)
            {
                error += "Password must be at least 6 characters\n";
            }


            // Phone number validation: not blank, must be digits only, at least 10 digits

            if (phoneNumber.Length == 0)
            {
                error += "Phone number cannot be blank\n";
            }
            else if (!phoneNumber.All(char.IsDigit))
            {
                error += "Phone number must contain only numbers\n";
            }
            else if (phoneNumber.Length < 10)
            {
                error += "Phone number must be at least 10 digits\n";
            }


            // Date created validation: not blank, must be a valid date, cannot be in the future

            if (dateCreated.Length == 0)
            {
                error += "Date created cannot be blank\n";
            }
            else
            {
                DateTime tempDate;

                if (!DateTime.TryParse(dateCreated, out tempDate))
                {
                    error += "Date created must be a valid date\n";
                }
                else if (tempDate > DateTime.Now)
                {
                    error += "Date created cannot be in the future\n";
                }
            }

            return error;
        }
    }
}