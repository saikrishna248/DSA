using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class CountingChar
    {

        public static void Counting()
        {
            string str = "this world is beautiful place and i live in it";
            char Comparing = 't';
            int Counttimes = TimesCount(str, Comparing);
            Console.WriteLine(Counttimes);
        }

        public static int TimesCount(string str, char Comparing)
        {
            char[] chStr = str.ToCharArray();
            int count = 0;
            //for (int i = 0; i <= chStr.Length - 1; i++)
            //{
            //    if (chStr[i] == Comparing)
            //    // if(chStr[i].Equals(Comparing))
            //    {
            //        count++;
            //    }
            //}

            foreach (char ch in str)
            {

                if (ch == Comparing)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
