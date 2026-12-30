// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;
using System.Text; //  For StringBuilder

public class ReverseAString
{
    public static void Demo2()
    {
        string input = "Hello World";
        string output1 = Reverse(input);
        string output2 = ReverseToCharArray(input);
        string output3 = ReverseStringBuilder(input);
        Console.WriteLine(output1 + "   Noraml");
        Console.WriteLine(output2 + "   ToCharArray");
        Console.WriteLine(output3 + "   StringBuilder");
    }
    public static string Reverse(string rev)
    {
        string reverse = "";
        for (int i = rev.Length - 1; i >= 0; i--)
        {
            reverse += rev[i];
        }

        return reverse;
    }
    public static string ReverseToCharArray(string rev)
    {
        char[] ch = rev.ToCharArray();
        Array.Reverse(ch);
        string reverse = new string(ch);   
        return reverse;
    }
    public static string ReverseStringBuilder(string rev)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = rev.Length - 1; i >= 0; i--)
        {
            sb.Append(rev[i]);
        }
        return sb.ToString();
    }
}