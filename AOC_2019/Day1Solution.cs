using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2019;

public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;
        
        for (int i = 0; i < data.Length; i++)
        {
            float value = MathF.Round(Int32.Parse(data[i]) / 3) - 2;

            result += (int)value;
        }

        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;
        for (int i = 0; i < data.Length; i++)
        {
            bool MoreToCalculate = true;

            int currentValue = Int32.Parse(data[i]);
            
            while (MoreToCalculate)
            {
              float value = MathF.Round(currentValue) / 3 - 2;

               result += (int)value;
                currentValue = (int)value;

                if(MathF.Round(value) / 3 - 2 <= 0)
                {
                    MoreToCalculate=false;
                }
            }


        }

        return result;
    }
}