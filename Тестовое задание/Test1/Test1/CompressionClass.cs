using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1
{
    public static class CompressorClass
    {
        public static string Compress(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            var result = new System.Text.StringBuilder();

            int i = 0;
            while (i < input.Length)
            {
                char currentC = input[i];
                int count = 1;
                while (i + count < input.Length && input[i + count] == currentC)
                {
                    count++;
                }

                result.Append(currentC);

                if (count > 1)
                {
                    result.Append(count);
                }
                i += count;
            }
            return result.ToString();
        }
    }
}
