using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2026;
public class Day2Solution : AOC.Interface.IDaySolution
{

    public int SolutionPart1(string[] data)
    {
        int result = 0;

        char[] waypoints = new char[] { 'r', 'o', 'y', 'g', 'b', 'v' };
        bool sameColor = true;
        var s = data[0];

        int counter = 0;

        int nextWaypointPosition = 0;
        int stepCounter = 0;

        while (counter < s.Length)
        {
            if (s[counter] == waypoints[nextWaypointPosition] && !sameColor)
            {
                sameColor = true;
                result += stepCounter;
                stepCounter = 0;
                counter++;
            } 
            else
            {
                nextWaypointPosition++;
                stepCounter++;
                sameColor = false;

                if (nextWaypointPosition == 6)
                {
                    nextWaypointPosition = 0;
                }
            }
        }
        
        return result;
    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;

        char[] waypoints = new char[] { 'r', 'o', 'y', 'g', 'b', 'v' };

        string s = data[0];

        char startChar = s[0];

        Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();

        for (int i = 0; i < s.Length; i++)
        {
            if (keyValuePairs.ContainsKey(s[i]))
            {
                keyValuePairs[s[i]]++;
            }
            keyValuePairs.TryAdd(s[i], 1);   

        }
        var rValue = 0;
        var oValue = 0;
        var yValue = 0;
        var gValue = 0;
        var bValue = 0;
        var vValue = 0;

        result = rValue + oValue + yValue + gValue + bValue + vValue;

        switch (startChar)
        {
            case 'r':
                rValue = keyValuePairs['r'] * 6;

                if(keyValuePairs.ContainsKey('o'))
                    oValue = keyValuePairs['o'] * 1;

                if (keyValuePairs.ContainsKey('y'))
                    yValue = keyValuePairs['y'] * 2;

                if (keyValuePairs.ContainsKey('g'))
                    gValue = keyValuePairs['g'] * 3;

                if (keyValuePairs.ContainsKey('b'))
                    bValue = keyValuePairs['b'] * 4;

                if (keyValuePairs.ContainsKey('v'))
                    vValue = keyValuePairs['v'] * 5;

                result = rValue + oValue + yValue + gValue + bValue + vValue;
                break;
            case 'o':
                break;
            case 'y':
                break;
            case 'g':
                break;
            case 'b':
                break;
            case 'v':
                break;
        }

        return result;

    }
}