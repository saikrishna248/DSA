using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class RemoveDuplicateChar
    {

        public static void RemoveDuplicate()
        {
            string str = "Banana";
            string result = RemoveDuplicate(str);
            Console.WriteLine(result);
        }

        public static string RemoveDuplicate(string str)
        {
           // char[] ch = str.ToCharArray();
            string res = "";
            for (int i = 0; i < str.Length; i++)
            {
                if (!res.Contains(str[i]))
                {
                    res += str[i];
                }
            }
            return res;
        }

      

    }
}
