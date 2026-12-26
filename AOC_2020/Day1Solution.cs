using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2020;

public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
       int result = 0;

        for (int i = 0; i < data.Length; i++)
        {
            var x = Int32.Parse(data[i]);

            for (int j = 0; j < data.Length; j++)
            {
                var y = Int32.Parse(data[j]);

                if(x + y == 2020)
                {
                    result = x * y; break;
                }
            }

        }

        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data.Length; i++)
        {
            var x = Int32.Parse(data[i]);

            for (int j = 0; j < data.Length; j++)
            {
                var y = Int32.Parse(data[j]);

                for (int k = 0; k < data.Length; k++)
                {
                    var z = Int32.Parse(data[k]);

                    if (x + y + z == 2020)
                    {
                        result = x * y * z; break;
                    }
                }

               
            }

        }

        return result;
    }
}