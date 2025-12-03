using System.ComponentModel;

namespace CentralCharacterInAString
{
    internal class WordCentralCharacter
    {
        /*10.Write a C# Sharp program to find the central character(s) in a given string. 
         * Return the middle character if the string length is odd and return two middle characters 
         * if the string length is even.
         Expected Output :
         Original string: Python
         Middle character(s) of the said string: th

         Original string: PHP
         Middle character(s) of the said string: H

         Original string: C#
         Middle character(s) of the said string: C#*/

        static void Main(string[] args)
        {
            Console.WriteLine("Enter any string: ");
            CentralCharacter(Console.ReadLine());
        }

        static string CentralCharacter(string text)
        {
            string myString = text;
            if (myString.Length % 2 == 0)
            {
                Console.WriteLine("The central number of a string when the string length is even is: " + myString.Substring((myString.Length / 2) - 1, 2));
            }
            else
            {
                Console.WriteLine("The central number of a string when the string length is odd is: " + myString[myString.Length / 2]);
            }
            return myString;
        }
    }
}
