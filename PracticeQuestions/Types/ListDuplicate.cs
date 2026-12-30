using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class ListDuplicate
    {

        public static void ListDuplicate3()
        {
            List<string> li = new List<string>() { "Apple", "Banana", "Apple", "Chess", "Bat" };
            List<string> Result = RemoveDup(li);
            List<string> PrintDup2 = PrintDup(li);

            foreach (var c in Result)
            {
                Console.WriteLine(c + " ");
            }
            Console.WriteLine("---------------------------------------------------");
            foreach (var item in PrintDup2)
            {
                Console.WriteLine(item + " ");
            }
        }

        public static List<string> RemoveDup(List<string> Dup)
        {
            List<string> Result = new List<string>();
            foreach (var c in Dup)
            {
                if (!Result.Contains(c))
                {
                    Result.Add(c);
                }

            }
            return Result;
        }

        public static List<string> PrintDup(List<string> Dup)
        {
            List<string> uniqueList = new List<string>();
            List<string> duplicateList = new List<string>();

            foreach (var c in Dup)
            {
                if (!uniqueList.Contains(c))
                {
                    uniqueList.Add(c);
                }
                else
                {
                    duplicateList.Add(c);
                }

            }
            return duplicateList;
        }


    }
}
