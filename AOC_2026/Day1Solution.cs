using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2026;
public class Day1Solution : AOC.Interface.IDaySolution
{
    public int SolutionPart1(string[] data)
    {
        int result = 0;

        Dictionary<string,int> dict = new Dictionary<string, int>();

        for (int i = 0; i < data.Length; i++)
        {
          var x = int.Parse(data[i]);

           if(dict.ContainsKey(x.ToString()))
            {
                dict[x.ToString()] = dict[x.ToString()] + 1;
            }
            else
            {
                dict.Add(x.ToString(), 1);
            }

        }

        dict = dict.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        var MaxValue = int.Parse(dict.Keys.FirstOrDefault());
        var MaxValue2 = int.Parse(dict.Keys.Skip(1).FirstOrDefault());
        var MaxValue3 = int.Parse(dict.Keys.Skip(2).FirstOrDefault());

        result = MaxValue * MaxValue2 * MaxValue3;


        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        Dictionary<string, int> dict = new Dictionary<string, int>();

        for (int i = 0; i < data.Length; i++)
        {
            var x = int.Parse(data[i]);

            if (dict.ContainsKey(x.ToString()))
            {
                dict[x.ToString()] = dict[x.ToString()] + 1;
            }
            else
            {
                dict.Add(x.ToString(), 1);
            }

        }

        dict = dict.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        dict = dict.Reverse().ToDictionary(x => x.Key, x => x.Value);

        var MaxValue = int.Parse(dict.Keys.FirstOrDefault());
        var MaxValue2 = int.Parse(dict.Keys.Skip(1).FirstOrDefault());
        var MaxValue3 = int.Parse(dict.Keys.Skip(2).FirstOrDefault());

        result = MaxValue * MaxValue2 * MaxValue3;


        return result;
    }

}