using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2015;
public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        string s = data[0];

        int value1 = 0;
        int value2 = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
                value1++;
            else
                value2++;
        }

        result = value1 - value2;
        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        string s = data[0];

        int value = 0;

        int count = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
              value++;
            else if (s[i] == ')')
              value--;

            if (value == -1)
            {
                count = i + 1;
                break;
            }    
        }

        result = count;
        return result;
    }

}