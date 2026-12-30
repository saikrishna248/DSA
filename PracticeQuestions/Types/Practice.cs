using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeQuestions.Types
{
    internal  class Practice
    {

        public static void SampleMethod()
        {
            object obj = "Hello";

            // ❌ Compile-time error
           // Console.WriteLine(obj).Length);  
            Console.WriteLine(((string)obj).Length);  // casting to string to access Length property
            object x = 10;
            x = "Hello";
            Console.WriteLine((string)x+ " HI"); // casting compulsory

            int xy = 10; // Removed 'readonly' modifier to fix CS0106
            // xy = 20;   // ❌ ERROR

            // Use 'xy' to fix CS0219
            Console.WriteLine(xy);
        }
        class Test
        {
            readonly int x = 20;

          //  x = 20; // ❌ not allowed, readonly fields can only be assigned in the declaration or in the constructor

            public Test()
            {
                 x = 10;          // ✅ allowed
               
            }

            public void Change()
            {
               //  x = 20;      // ❌ not allowed
            }

            class Parent
            {
                public void StateA()
                {
                    Console.WriteLine("Parent StateA");
                }
            }

            class Child : Parent
            {
                readonly int hel = 10;

                public new void StateA()
                {
                    Console.WriteLine("Child StateA");
                   

                }
            }

        }
    }
}
