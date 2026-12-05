using Microsoft.AspNetCore.Mvc;
using AOC.Interface;
using AOC.Api.Services;
using System.Collections.Generic;
using System.Linq;

namespace AOC.Api.Controllers;

/// <summary>
/// Refactored controller using Option C (Repository) and Option D (Strategy + Factory).
///
/// Design patterns used:
/// - Dependency Injection: IAocFacadeFactory and IPuzzleDataRepository are injected,
///   making the controller easy to test with mocks.
/// - Strategy Pattern: Each IAocFacade is a strategy for a specific year's puzzles.
///   The controller delegates to facade.SolvePart(day, part, data) without knowing
///   the concrete type.
/// - Factory Pattern: IAocFacadeFactory centralizes discovery and creation of
///   facade strategies via assembly scanning. No hardcoded year loop.
/// - Repository Pattern: IPuzzleDataRepository abstracts file I/O so the controller
///   doesn't know about data paths or file system concerns.
/// </summary>
[ApiController]
[Route("api/aoc")]
public class AocController : ControllerBase
{
    private readonly IAocFacadeFactory _facadeFactory;
    private readonly IPuzzleDataRepository _dataRepository;

    /// <summary>
    /// Constructor injection of factory and repository.
    /// No direct instantiation of facades or file I/O here.
    /// </summary>
    public AocController(IAocFacadeFactory facadeFactory, IPuzzleDataRepository dataRepository)
    {
        _facadeFactory = facadeFactory;
        _dataRepository = dataRepository;
    }

    // GET: api/aoc/years
    [HttpGet("years")]
    public ActionResult<IEnumerable<YearInfo>> GetYears()
    {
        var years = new List<YearInfo>();
        foreach (var year in _facadeFactory.GetAvailableYears())
        {
            years.Add(new YearInfo
            {
                Year = year,
                HasDay1 = _facadeFactory.HasFacade(year),
                HasDay2 = _facadeFactory.HasFacade(year)
            });
        }
        return Ok(years);
    }

    // GET: api/aoc/years/{year}/days
    [HttpGet("years/{year}/days")]
    public ActionResult<IEnumerable<DayInfo>> GetDays(int year)
    {
        if (!_facadeFactory.HasFacade(year))
        {
            return NotFound($"No facade registered for year {year}.");
        }

        // Return all days supported by the facade for this year.
        var supportedDays = _facadeFactory.GetSupportedDays(year);
        return supportedDays.Select(day => new DayInfo
        {
            Day = day,
            HasPart1 = true,
            HasPart2 = true
        }).ToArray();
    }

    // GET: api/aoc/years/{year}/day/{day}/part1
    [HttpGet("years/{year}/day/{day}/part1")]
    public ActionResult<object> GetPart1(int year, int day)
    {
        var facade = _facadeFactory.GetFacade(year);
        if (facade == null)
        {
            return NotFound($"No facade registered for year {year}.");
        }

        var data = _dataRepository.GetDayData(year, day);
        if (!_dataRepository.DayDataExists(year, day))
        {
            return NotFound($"No data file found for year {year}, day {day}.");
        }

        // Strategy pattern: delegate to the facade strategy - no reflection needed.
        var result = facade.SolvePart(day, 1, data);
        return Ok(result);
    }

    // GET: api/aoc/years/{year}/day/{day}/part2
    [HttpGet("years/{year}/day/{day}/part2")]
    public ActionResult<object> GetPart2(int year, int day)
    {
        var facade = _facadeFactory.GetFacade(year);
        if (facade == null)
        {
            return NotFound($"No facade registered for year {year}.");
        }

        var data = _dataRepository.GetDayData(year, day);
        if (!_dataRepository.DayDataExists(year, day))
        {
            return NotFound($"No data file found for year {year}, day {day}.");
        }

        // Strategy pattern: delegate to the facade strategy - no reflection needed.
        var result = facade.SolvePart(day, 2, data);
        return Ok(result);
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
