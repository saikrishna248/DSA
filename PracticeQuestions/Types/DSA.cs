using System;
using System.Collections.Generic;

namespace PracticeQuestions.Types
{
    internal class DSA
    {
        public void MGetData()
        {
            #region LongestSubString
            string str = "minimalist";
            string Long = LongSubstring(str);
            Console.WriteLine(Long);
            #endregion

            #region Annagrams
            string[] strs = { "eat", "tea", "tan", "ate", "nat", "bat" };
            var result = Annagram(strs);
            ////string[] group = {"eat", "tea", "ate"};
            ////string.Join(separator, collection) 
            ////It combines all items into one string using a separator.
            ////in below one group return avuthundhi each time

            foreach (var ch in result)
            {
                Console.WriteLine(string.Join(",", ch));

            }
            #endregion



        }
        public static string LongSubstring(string str)
        {
            HashSet<char> set = new HashSet<char>();
            int start = 0;
            int maxLength = 0;
            int left = 0;
            for (int right = 0; right < str.Length; right++)
            {
                while (set.Contains(str[right])) //3
                {
                    set.Remove(str[left]); //ni 
                    left++;
                }
                set.Add(str[right]);
                if (right - left + 1 > maxLength)
                {
                    maxLength = right - left + 1;
                    start = left;
                }

            }
            return str.Substring(start, maxLength);

        }

        public static List<List<string>> Annagram(string[] strs)
        {
            Dictionary<string, List<string>> Dict = new Dictionary<string, List<string>>();
            foreach (string word in strs)
            {
                char[] ch = word.ToCharArray();
                Array.Sort(ch);
                string key = new string(ch); //aet

                if (!Dict.ContainsKey(key))
                {
                    Dict[key] = new List<string>();
                }
                Dict[key].Add(word);
            }
            return new List<List<string>>(Dict.Values);
        }


    }
}
