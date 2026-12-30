using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal class FindMissingNumber
    {

        public static void FindNumber()
        {
            int[] input = { 1, 2, 3, 5 };
            int output = 0;
            int inputLength = input.Length + 1; //5
            int OrgSum = inputLength * ((inputLength + 1) / 2); //15
            int sum = 0;
            foreach(int A in input)
            {
                sum += A;
            }
            output = OrgSum - sum;
            Console.WriteLine(output);
        }

        public static void FindMissing() 
        {
            int[] input = { 61, 62,  65 };   //need to find 63

            int min = input[0];
            int max = input[0];
            for(int i=1 ;i < input.Length;i++)
            {
                if (min > input[i])
                {
                    min = input[i];
                }
                if(max < input[i] )
                {
                    max = input[i];
                }
            }
            int MissingNum = 0;

            List<int> missing = new List<int>();

           for(int A = min; A < max;A++)
            {
                if(!input.Contains(A))
                {
                   // MissingNum = A;
                    missing.Add(A);
                }
            }
           foreach(int A in missing)
            {
                Console.Write(A + " ");

            }
           // Console.WriteLine(MissingNum);
           
            
        }


        public static void Sorting()
        {
            int[] Arrsort = {10 , 17, 67 , 15, 12, };

            //Array.Sort(Arrsort);

            //foreach (int A in Arrsort)
            //{
            //    Console.Write(A + " ");
            //}

            //Idhi bubble sorting normal sorting kindha chudu in RemoveDuplicate2 , Check below for selection sorting
            for (int i = 0; i < Arrsort.Length; i++)
            {
                for (int j = 1; j < Arrsort.Length - i - 1; j++)
                {
                    if (Arrsort[j] > Arrsort[j + 1])
                    {
                        int temp = Arrsort[j];
                        Arrsort[j] = Arrsort[j + 1];
                        Arrsort[j + 1] = temp;
                    }
                }
            }
            foreach (int A in Arrsort)
            {
                Console.Write(A + " ");
            }

            //Easy one using List and Array.Sort() method
            List<int> li = new List<int> { 4, 77, 23, 3 };
            int[] a = li.ToArray(); //Array.Sort(a); // shortcut
            for (int i = 0; i < a.Length - 1; i++)
            {
                int minindex = i;
                for (int j = minindex + 1; j < a.Length; j++)
                {
                    if (a[minindex] > a[j])
                    {
                        minindex = j;
                    }
                }
                int temp = a[minindex];
                a[minindex] = a[i];
                a[i] = temp;
            }
            foreach (int val in a)
            {
                Console.WriteLine(val);
            }

        }


        public static void RemoveDuplicate2()
        {
            // Array without using Array.Sort() method
            int[] arr = { 4, 6, 2, 1, 7 }; // 5
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[minIndex] > arr[j])
                    {
                        minIndex = j;
                    }   
                }
                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }
            // Array.Sort(arr);
            foreach (int item in arr)
            {
                Console.WriteLine(item);
            }

        }



    }
}
