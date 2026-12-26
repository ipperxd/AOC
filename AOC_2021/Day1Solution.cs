using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2021;

public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
       int result = 0;

        for (int i = 1; i < data.Length; i++)
        {
            if (Int32.Parse(data[i - 1]) < Int32.Parse(data[i]))
            {
                result++;
            }
        }

        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        int windowSize = 3;

        List<int> inputs = new List<int>();
        List<int> sumList = new List<int>();

        for(int i = 0; i < data.Length; i++)
        {
            inputs.Add(Int32.Parse(data[i]));
        }
        int[] arr = inputs.ToArray();

        for (int i = 0; i < arr.Length - windowSize + 1; i++)
        {
            int currentSum = 0;

            for(int j = 0; j < windowSize; j++)
            {
                currentSum = currentSum + arr[i + j];
            }

            sumList.Add(currentSum);
        }


        for(int i = 1; i < sumList.Count; i++)
        {
            if (sumList[i - 1] < sumList[i])
                result++;
        }

        return result;
    }
}