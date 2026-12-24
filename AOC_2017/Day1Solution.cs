using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2017;
public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data[0].Length; i++)
        {
            int nextIndex = (i + 1) % data[0].Length;
            if (data[0][i] == data[0][nextIndex])
            {
                result += Int32.Parse(data[0][i].ToString());
            }
        }


        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data[0].Length; i++)
        {
            int nextIndex = (i + (data[0].Length / 2)) % data[0].Length;
            if (data[0][i] == data[0][nextIndex])
            {
                result += Int32.Parse(data[0][i].ToString());
            }
        }

        return result;
    }


  

}