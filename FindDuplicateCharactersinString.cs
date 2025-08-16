using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    public static class FindDuplicateCharactersinString
    {
       public static List<char> FindDuplicateCharacters(string input)
        {
            var result = new List<char>();

            if (string.IsNullOrEmpty(input))
                return result;

            // Dictionary to store frequencies
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in input.ToLower())
            {
                if (char.IsLetter(c)) // Only alphabetic
                {
                    if (freq.ContainsKey(c))
                        freq[c]++;
                    else
                        freq[c] = 1;
                }
            }

            // Collect duplicates
            foreach (var kvp in freq)
            {
                if (kvp.Value > 1)
                    result.Add(kvp.Key);
            }

            return result;
        }






    }
}
