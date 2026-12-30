using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class FirstNonRepeated
    {
        public static void FirstNonRepeatedChar()
        {
            string st = "banana";
            string dup = "";

            // Step 1: create string with unique characters
            for (int i = 0; i < st.Length; i++)
            {
                if (!dup.Contains(st[i]))
                {
                    dup += st[i];
                }
            }
            //dup = ban

            // Step 2: find first non-repeated character
            char firstNonRepeated = '\0';

            for (int i = 0; i < dup.Length; i++)
            {
                int count = 0;

                for (int j = 0; j < st.Length; j++)
                {
                    if (dup[i] == st[j])
                    {
                        count++;
                    }
                }

                if (count == 1)
                {
                    firstNonRepeated = dup[i];
                    break; // VERY IMPORTANT
                }
            }

            Console.WriteLine(firstNonRepeated);
        }
    

    }
}
