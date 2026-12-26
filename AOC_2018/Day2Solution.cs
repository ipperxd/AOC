using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2018;
public class Day2Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data.Length; i++)
        {
            string line = data[i];
            char first = '\0';
            char last = '\0';

            for (int j = 0; j < line.Length; j++)
            {
                if (char.IsDigit(line[j]))
                {
                    if (first == '\0') first = line[j];
                    last = line[j];
                }
            }

            if (first != '\0' && last != '\0')
            {
                var x = first.ToString() + last.ToString();
                result += int.Parse(x);
            }
        }

        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        List<string> words = new List<string> 
        { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
           "1","2","3","4","5","6","7","8","9"
        };

        for (int i = 0; i < data.Length; i++)
        {
            string line = data[i];
            int first = -1;
            int last = -1;
            string remaining = line;

            while (remaining.Length > 0)
            {
                bool found = false;

                // Check for word numbers first
                for (int w = 0; w < words.Count; w++)
                {
                    string word = words[w];
                    if (word.Length <= remaining.Length && remaining.StartsWith(word))
                    {
                        int num = w < 9 ? w + 1 : w - 8; // "one" at index 0 -> 1, "9" at index 17 -> 9
                        if (first == -1) first = num;
                        last = num;
                        remaining = remaining.Substring(word.Length - 1); // overlap by 1 char
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    // Check for single digit
                    if (char.IsDigit(remaining[0]))
                    {
                        if (first == -1) first = int.Parse(remaining[0].ToString());
                        last = int.Parse(remaining[0].ToString());
                        remaining = remaining.Substring(1);
                    }
                    else
                    {
                        remaining = remaining.Substring(1);
                    }
                }
            }

            if (first != -1 && last != -1)
            {
                var x = first.ToString() + last.ToString();
                result += int.Parse(x);
            }
        }

        return result;
    }
}