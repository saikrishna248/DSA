using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class InterviewQuestion
    {


        public static void InterView()
        {
            string input = "listen";
            List<string> strOutput = new List<string> { "enlist", "silent", "inlets", "hello", "world" };
            List<string> result = OutPut(strOutput, input);
            foreach (var ch2 in result)
            {
                Console.WriteLine(ch2);
            }
        }

        public static List<string> OutPut(List<string> OutPut2, string input)
        {
            List<string> Result = new List<string>();

            foreach (var ch2 in OutPut2)
            {
                string compare = ch2;
                int count = 0;
                foreach (char ch in compare)
                {
                    if (input.Contains(ch))
                    {
                        count++;
                    }
                    else
                    {
                        count = 0;
                    }
                }
                if (count > 0)
                {
                    Result.Add(compare);
                }

            }
            return Result;
        }
    } 

}
