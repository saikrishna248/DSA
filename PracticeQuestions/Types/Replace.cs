using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class Replace
    {

        public static void Demo()
        {
            string str = "Hello world hh";
            char old = 'h';
            char newChar = 'a';
            string Result = str.Replace(old, newChar);  // short cut method
            string Result2 = Rep(str, old, newChar);
            Console.WriteLine(Result);
            Console.WriteLine(Result2);

        }
        public static string Rep(string str, char old, char newChar)
        {
            char[] ch = str.ToCharArray();
            for (int i = 0; i <= ch.Length - 1; i++)
            {
                if (ch[i] == old)
                {
                    ch[i] = newChar;
                }
            }
            return new string(ch);
        }

    }
}
