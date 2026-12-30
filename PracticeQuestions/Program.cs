using PracticeQuestions.Types;
using System;



namespace PracticeQuestions
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Practice Questions ===\n");

            // Just change or uncomment the one you want to test

            //Replace.Demo();         // ← run Replace
            // ReverseAString.Demo2();  // ← run Reverse
            //ListDuplicate.ListDuplicate3(); // Remove Duplicates from a List
            //CountingChar.Counting();
            //Palindrome.PalinDromeCheck();
            //  RemoveDuplicateChar.RemoveDuplicate();
            // InterviewQuestion.InterView();
            //  FindMissingNumber.FindNumber();
            //Practice FindMissingNumber.FindMissing();

            //  FindMissingNumber.Sorting();

            // Practice.SampleMethod();
            DSA dSA = new DSA();
        //    dSA.MGetData();

            DSA_Array dSA_Array = new DSA_Array();
            dSA_Array.Get_DSA_Arry();

            Console.ReadKey();
        }
    }
}