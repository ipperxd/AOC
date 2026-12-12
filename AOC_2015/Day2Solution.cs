using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2015;
public class Day2Solution : AOC.Interface.IDaySolution
{
    // RULE: 2*l*w + 2*w*h + 2*h*l

    public int SolutionPart1(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data.Length; i++)
        {
            var l = 0;
            var h = 0;
            var w = 0;

            for (int j = 0; j < data[i].Length; j++)
            {
                if (data[i][j] == 'X' && l == 0 )
                    l = Int32.Parse(data[i].Substring(0, data[i][j - 1]));

            }
        }

        return result;
        
    }

    public int SolutionPart2(string[] data)
    {
        throw new NotImplementedException();
    }


    private int GetResultForPart1(int l, int w, int h)
    {
        int sum = 0;

        int value1 = 2 * l * w;
        int value2 = 2 * w * h;
        int value3 = 2 * h * l;

        sum = value1 + value2 + value3;

        return sum;
    }
}