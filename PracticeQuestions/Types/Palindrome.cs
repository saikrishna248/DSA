using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class Palindrome
    {

        public static void PalinDromeCheck()
        {
            string str = "Madam";
            bool result = Palindrome2(str);
            Console.WriteLine(result);
            var a = "Hello";
            dynamic b = "Hello";
            object c = "Hello";
            Console.WriteLine(a.Length);
            Console.WriteLine(b.Length);
        //  Console.WriteLine(c.Length); Need Casting , gets error at compile time because object type does not have Length property
            Console.WriteLine(((string)c).Length);
        }
        public static bool Palindrome2(string str)
        {
            string check = str.ToLower();
            char[] ch = check.ToCharArray();

            //Array.Reverse(ch);
            //string arr = new string(ch);
            

            string rev = "";

            for (int i = ch.Length - 1; i >= 0; i--)
            {
                rev += ch[i];
            }

            if (check.Equals(rev))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
