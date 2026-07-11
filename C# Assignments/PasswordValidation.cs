using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Assignments
{
    internal class PasswordValidation
    {
        public static void DisplayPassword()
        {
            Console.WriteLine("Enter your password.");
            while (true)
            {
                string password = Console.ReadLine();
                if (PasswordVerification(password))
                {
                    Console.WriteLine("Valid Password.");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Password");
                    Console.WriteLine("Password must contain atleast a number");
                    Console.WriteLine("Password must contain atleast 11 character");
                    Console.WriteLine("Password must have an uppercase character");
                }
            }
        }

        public static bool PasswordVerification(string password)
        {
            bool isNumber = false;
            bool isUpper = false;
            if(password.Length < 11)
            {
                return false;
            }
            foreach(var c in password)
            {
                if (char.IsDigit(c))
                {
                    isNumber = true;
                }
                if (char.IsUpper(c))
                {
                    isUpper = true;
                }
            }
            return isNumber && isUpper;
        }
    }
}
