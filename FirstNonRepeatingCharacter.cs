using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal class FirstNonRepeatingCharacter
    {

       public static char? FirstUniqueCharacter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return null;

            Dictionary<char, int> freq = new Dictionary<char, int>();

            // Count occurrences
            foreach (char c in input)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            // Find first with count == 1
            foreach (char c in input)
            {
                if (freq[c] == 1)
                    return c;
            }

            return null; // none found
        }

    }
}
