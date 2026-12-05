using Microsoft.AspNetCore.Mvc;
using AOC;
using AOC.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOC.Api.Controllers;

[ApiController]
[Route("api/aoc")]
public class AocController : ControllerBase
{
    private readonly Dictionary<int, IAocFacade> _facades = new();
    private readonly Dictionary<int, string[]> _dataCache = new();

    public AocController()
    {
        // Initialize all year facades from 2015 to 2026
        for (int y = 2015; y <= 2026; y++)
        {
            var facadeType = Type.GetType($"AOC_{y}.FacadeYear{y}");
            if (facadeType != null)
            {
                _facades[y] = (IAocFacade)Activator.CreateInstance(facadeType)!;
                // Load data for Day 1 (data files live in each year project's data/ folder)
                var dataPath = Path.Combine($"AOC_{y}", "data", $"{y}Day1.txt");
                if (System.IO.File.Exists(dataPath))
                {
                    _dataCache[y] = System.IO.File.ReadAllLines(dataPath);
                }
            }
        }
    }

    // GET: api/aoc/years
    [HttpGet("years")]
    public ActionResult<IEnumerable<YearInfo>> GetYears()
    {
        var years = new List<YearInfo>();
        for (int y = 2015; y <= 2026; y++)
        {
            var hasFacade = _facades.ContainsKey(y);
            years.Add(new YearInfo
            {
                Year = y,
                HasDay1 = hasFacade,
                HasDay2 = hasFacade
            });
        }
        return Ok(years);
    }

    // GET: api/aoc/years/{year}/days
    [HttpGet("years/{year}/days")]
    public ActionResult<IEnumerable<DayInfo>> GetDays(int year)
    {
        if (!_facades.ContainsKey(year))
        {
            return NotFound();
        }

        return new DayInfo[]
        {
            new DayInfo { Day = 1, HasPart1 = true, HasPart2 = true },
            new DayInfo { Day = 2, HasPart1 = true, HasPart2 = true }
        };
    }

    // GET: api/aoc/years/{year}/day/{day}/part1
    [HttpGet("years/{year}/day/{day}/part1")]
    public ActionResult<int> GetPart1(int year, int day)
    {
        if (!_facades.ContainsKey(year))
        {
            return NotFound();
        }

        var facade = _facades[year];
        var data = _dataCache.GetValueOrDefault(year) ?? LoadData(year, day);
        var methodName = $"Day{day}Part1";
        var method = facade.GetType().GetMethod(methodName);
        if (method == null)
        {
            return NotFound($"Method {methodName} not found");
        }

        var result = method.Invoke(facade, new[] { data });
        return (int)result;
    }

    // GET: api/aoc/years/{year}/day/{day}/part2
    [HttpGet("years/{year}/day/{day}/part2")]
    public ActionResult<int> GetPart2(int year, int day)
    {
        if (!_facades.ContainsKey(year))
        {
            return NotFound();
        }

        var facade = _facades[year];
        var data = _dataCache.GetValueOrDefault(year) ?? LoadData(year, day);
        var methodName = $"Day{day}Part2";
        var method = facade.GetType().GetMethod(methodName);
        if (method == null)
        {
            return NotFound($"Method {methodName} not found");
        }

        var result = method.Invoke(facade, new[] { data });
        return (int)result;
    }

    private string[] LoadData(int year, int day)
    {
        var path = Path.Combine($"AOC_{year}", $"{year}Day{day}.txt");
        if (System.IO.File.Exists(path))
            return System.IO.File.ReadAllLines(path);
        return Array.Empty<string>();
    }
}

public class YearInfo
{
    public int Year { get; set; }
    public bool HasDay1 { get; set; }
    public bool HasDay2 { get; set; }
}

public class DayInfo
{
    public int Day { get; set; }
    public bool HasPart1 { get; set; }
    public bool HasPart2 { get; set; }
}