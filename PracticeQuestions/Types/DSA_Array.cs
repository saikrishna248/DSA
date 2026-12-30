using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticeQuestions.Types
{
    internal class DSA_Array
    {
        public void Get_DSA_Arry()
        {
            #region  1.Find the missing number in a given integer array of 1 to 100.
            //here i am taking up to 5
            int[] a = { 1, 2, 4, 5 };
            int missing = MissingNum(a);
            Console.WriteLine(missing);
            #endregion

            #region 2.Find the duplicate number on a given integer array.
            int[] b = { 5, 1, 4, 2, 3, 2 };
            int duplicate = Fduplicate(b);
            Console.WriteLine(duplicate);
            #endregion

            #region 3. Find the largest and smallest number in an unsorted integer array.
            int[] c = { 5, 12, 4, 22, 38, 27 };
            int[] Ans = Largest(c);
            Console.WriteLine("min is " +   Ans[0]);
            Console.WriteLine("max is " + Ans[1]);
            #endregion
        }
        static int MissingNum(int[] a)
        {
            int n = a.Length + 1;
            int sum = n * (n + 1) / 2;
            int Arrsum = 0;
            foreach (int num in a)
            {
                Arrsum = Arrsum + num;
            }

            return (sum - Arrsum);

        }

        static int Fduplicate(int[] a) 
        {
            HashSet<int> hs = new HashSet<int>();

            foreach (int num in a)
            {
                //hs.Add(num) → true
                // !true → false
                //👉 if (false) → skip block
                //👉 Loop continues ✅

                //hs.Add(num) → false
                //!false → true
                //👉 if (true) → enter block
                //👉 return num; → method exits 🚀

                if (!hs.Add(num))
                {
                    return num;
                }
            }

            return -1;
        }

        static int[] Largest(int[] a)
        {
            int min = a[0];
            int max = a[0];
            foreach(int num in a)
            {
                if (num > max)
                {
                    max = num;
                }
                if (num < min)
                {
                    min = num;
                }
            }

            return new int[] { min, max };
        }
    }
}
