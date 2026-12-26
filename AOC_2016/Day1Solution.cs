using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOC_2016;
public class Day1Solution : AOC.Interface.IDaySolution
{
    private enum Direction
    {
        North,
        East,
        South,
        West
    }
    public int SolutionPart1(string[] data)
    {
      int result = 0;
      int startPositionX = 0;
      int startPositionY = 0;
      var currentPosition = Direction.North;

      var dataArray = data[0].Split(", ");

        for (int i = 0; i < dataArray.Length; i++)
        {
            var direction = dataArray[i][0];
            var distance = Int32.Parse(dataArray[i].Substring(1));
            if (direction == 'R')
            {
                currentPosition = GetNewDirection(currentPosition, direction);
                MoveInDirection(currentPosition, distance, ref startPositionX, ref startPositionY);
            }
            else if (direction == 'L')
            {
                currentPosition = GetNewDirection(currentPosition, direction);
                MoveInDirection(currentPosition, distance, ref startPositionX, ref startPositionY);
            }
     
        }

        result = Math.Abs(startPositionX) + Math.Abs(startPositionY);

        return result;

    }

    public int SolutionPart2(string[] data)
    {
        int result = 0;
        int startPositionX = 0;
        int startPositionY = 0;
        var currentPosition = Direction.North;

        var dataArray = data[0].Split(", ");

        bool found = false;

        List<Tuple<int, int>> VisitedPosition = new List<Tuple<int, int>>();

        for (int i = 0; i < dataArray.Length; i++)
        {
            var direction = dataArray[i][0];
            var distance = Int32.Parse(dataArray[i].Substring(1));
            if (direction == 'R' && !found)
            {
                currentPosition = GetNewDirection(currentPosition, direction);
                for (int j = 0; j < distance; j++)
                {
                    MoveInDirection(currentPosition, 1, ref startPositionX, ref startPositionY);

                    int currentX = startPositionX;
                    int currentY = startPositionY;

                    Tuple<int, int> currentPositionTuple = new Tuple<int, int>(currentX, currentY);

                    if (VisitedPosition.Contains(currentPositionTuple))
                    {
                        found = true;
                        break;
                    }
                    else
                        VisitedPosition.Add(currentPositionTuple);
                }
            }
            else if (direction == 'L' && !found)
            {
                currentPosition = GetNewDirection(currentPosition, direction);
                for (int j = 0; j < distance; j++)
                {
                    MoveInDirection(currentPosition, 1, ref startPositionX, ref startPositionY);

                    int currentX = startPositionX;
                    int currentY = startPositionY;

                    Tuple<int, int> currentPositionTuple = new Tuple<int, int>(currentX, currentY);

                    if (VisitedPosition.Contains(currentPositionTuple))
                    {
                        found = true;
                        break;
                    }
                    else
                        VisitedPosition.Add(currentPositionTuple);
                }
            }
        }

        result = Math.Abs(startPositionX) + Math.Abs(startPositionY);

        return result;
    }

    private void MoveInDirection(Direction currentDirection, int distance, ref int startPositionX, ref int startPositionY)
    {
        switch (currentDirection)
        {
            case Direction.North:
                startPositionY += distance;
                break;
            case Direction.East:
                startPositionX += distance;
                break;
            case Direction.South:
                startPositionY -= distance;
                break;
            case Direction.West:
                startPositionX -= distance;
                break;
        }
    }

    private Direction GetNewDirection(Direction currentDirection, char turnDirection)
    {
        Direction newDirection = currentDirection;
        if (turnDirection == 'R')
        {
            switch (currentDirection)
            {
                case Direction.North:
                    newDirection = Direction.East;
                    break;
                case Direction.East:
                    newDirection = Direction.South;
                    break;
                case Direction.South:
                    newDirection = Direction.West;
                    break;
                case Direction.West:
                    newDirection = Direction.North;
                    break;
            }
        }
        else if (turnDirection == 'L')
        {
            switch (currentDirection)
            {
                case Direction.North:
                    newDirection = Direction.West;
                    break;
                case Direction.East:
                    newDirection = Direction.North;
                    break;
                case Direction.South:
                    newDirection = Direction.East;
                    break;
                case Direction.West:
                    newDirection = Direction.South;
                    break;
            }
        }
        return newDirection;
    }

    
}