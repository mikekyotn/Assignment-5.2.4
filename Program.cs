using System.ComponentModel.DataAnnotations;

namespace Assignment_5._2._4
{
    //Write a program to check whether a given string is Palindrome or not using recursion.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintOutput("RADAR");
            PrintOutput("radAR");
            PrintOutput("HannaH");
            PrintOutput("Palindrome");

            Console.ReadKey();
        }

        static bool IsPalindrome(string s)
        {
            if (s.Length <= 3)
            {
                return String.Equals(s[0], s[s.Length-1]);
            }
            if (String.Equals(s[0], s[s.Length-1]))
            {
                return IsPalindrome(s.Substring(1, s.Length-2));
            }
            else
            {
                return false;
            }
        }
        static void PrintOutput(string input)
        {
            Console.Write($"Checking if {input} is a Palindrome: ");
            Console.WriteLine(IsPalindrome(input));
        }
    }
}
