using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace C__Assignments
{
    internal class AsterikedNumber
    {
        public static void AsterikedPhoneNumber()
        {
            Console.WriteLine("Enter your 11 number.");
            while (true)
            {
                string phoneNumber = Console.ReadLine();

                if (!phoneNumber.All(char.IsDigit))  //If all the character (char) in my phonenumber is not digit
                {
                    Console.WriteLine("Invalid input. Enter 11 digit number");
                    continue;
                }
                else if (string.IsNullOrEmpty(phoneNumber))
                {
                    Console.WriteLine("Number cannot be empty."); 
                    continue;
                }
                else if(phoneNumber.Length < 11)
                {
                    Console.WriteLine("Number too low. Must be 11 digits");
                    continue;
                }
                else if(phoneNumber.Length > 11)
                {
                    Console.WriteLine("Number too high. Must be 11 digits");
                    continue;
                }
                AsterikedPhoneNumberVerify(phoneNumber);
                break;
            }
        }

        public static void AsterikedPhoneNumberVerify(string phoneNumber)
        {
            for(int i = 0; i <= phoneNumber.Length; i++)
            {
                if (i > 7)
                {
                    Console.Write("*");
                }
                else
                {
                    Console.Write(phoneNumber[i]);
                }
            }
        }

    }
}
