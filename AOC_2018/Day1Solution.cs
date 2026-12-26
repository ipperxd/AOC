using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2018;
public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        for (int i = 0; i < data.Length; i++)
        {
            if (data[i][0] == '+')
            {
                result += Int32.Parse(data[i].Substring(1));
            }
            else
            {
                result -= Int32.Parse(data[i].Substring(1));
            }
        }


        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;
        int index = 0;
        int frequency = 0;

        bool resultFound = false;

        List<int> results = new List<int>();


        while (!resultFound)
        {
            for ( index = 0; index < data.Length; index++)
            {
                if (data[index][0] == '+')
                {
                    frequency += Int32.Parse(data[index].Substring(1));
                }
                else
                {
                    frequency -= Int32.Parse(data[index].Substring(1));
                }

                if (results.Contains(frequency))
                {
                    resultFound = true;
                    break;
                }
                else
                    results.Add(frequency);
                
            }

            if (index == data.Length)
            {
                index = 0;
            }
        }


        

        result = frequency;

        return result;
    }



}