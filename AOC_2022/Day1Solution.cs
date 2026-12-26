using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2022;

public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        int currentSum = 0;
        List<int> sumlist = new List<int>();
        
        for (int i = 0; i < data.Length; i++)
        {
            if(data[i] == "")
            {
                sumlist.Add(currentSum);
                currentSum = 0;
            }
            else
            {
                currentSum += Int32.Parse(data[i]);
            }
        }
        sumlist.Add(currentSum);

        result = sumlist.Max();

        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        int currentSum = 0;
        List<int> sumlist = new List<int>();

        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] == "")
            {
                sumlist.Add(currentSum);
                currentSum = 0;
            }
            else
            {
                currentSum += Int32.Parse(data[i]);
            }
        }
        sumlist.Add(currentSum);
        sumlist.Sort();

        result = sumlist[sumlist.Count - 1] + sumlist[sumlist.Count - 2] + sumlist[sumlist.Count - 3];

        return result;
    }
}