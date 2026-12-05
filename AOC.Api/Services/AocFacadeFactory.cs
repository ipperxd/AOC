using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using AOC.Interface;

namespace AOC.Api.Services;

/// <summary>
/// Option D - Strategy Pattern + Factory Pattern (Implementation)
/// Discovers all IAocFacade implementations across referenced assemblies
/// at startup, eliminating the need for a hardcoded year loop (2015-2026)
/// and fixing the Type.GetType limitation that couldn't find types
/// in referenced assemblies.
///
/// Strategy Pattern: Each IAocFacade is a strategy for solving a specific
/// year's puzzles. The controller delegates to the appropriate strategy
/// based on the requested year.
///
/// Factory Pattern: Centralizes creation and lookup of facade instances.
/// New years are discovered automatically via assembly scanning - no code
/// changes needed when adding AOC_2027, AOC_2028, etc.
/// </summary>
public class AocFacadeFactory : IAocFacadeFactory
{
    private readonly Dictionary<int, IAocFacade> _facades = new();
    private readonly Dictionary<int, HashSet<int>> _supportedDays = new();
    private static readonly Regex DayRegex = new(@"^Day(\d+)Part\d+$", RegexOptions.Compiled);

    public AocFacadeFactory()
    {
        // Explicitly load all year project assemblies so they appear in
        // AppDomain.CurrentDomain.GetAssemblies(). Referenced assemblies are
        // not automatically loaded into the AppDomain until a type from them
        // is referenced, so we must load them manually here.
        for (int year = 2015; year <= 2026; year++)
        {
            try
            {
                Assembly.Load($"AOC_{year}");
            }
            catch (FileNotFoundException)
            {
                // Assembly may not exist yet for future years; skip gracefully.
            }
        }

        // Scan all loaded assemblies for types implementing IAocFacade.
        // This is more robust than Type.GetType($"{namespace}.{typeName}")
        // which only searches the executing assembly and System.* assemblies,
        // and cannot find types defined in referenced project DLLs.
        var facadeTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly =>
            {
                try
                {
                    return assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException)
                {
                    // Some assemblies may fail to load types; skip them gracefully.
                    return Enumerable.Empty<Type>();
                }
            })
            .Where(t => typeof(IAocFacade).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .ToList();

        foreach (var facadeType in facadeTypes)
        {
            // Extract year from type name convention: FacadeYear2025 -> 2025
            var typeName = facadeType.Name;
            if (typeName.StartsWith("FacadeYear") && typeName.Length > "FacadeYear".Length)
            {
                var yearString = typeName.Substring("FacadeYear".Length);
                if (int.TryParse(yearString, out var year))
                {
                    // Instantiate the facade and register it by year
                    var facade = (IAocFacade)Activator.CreateInstance(facadeType)!;
                    _facades[year] = facade;

                    // Discover supported days by reflecting on Day{day}Part{part} methods.
                    var days = facadeType.GetMethods()
                        .Where(m => m.Name.StartsWith("Day") && m.Name.Length > 3)
                        .Select(m => DayRegex.Match(m.Name))
                        .Where(m => m.Success)
                        .Select(m => int.Parse(m.Groups[1].Value))
                        .Distinct()
                        .OrderBy(d => d)
                        .ToHashSet();
                    _supportedDays[year] = days;
                }
            }
        }
    }

    public IAocFacade? GetFacade(int year)
    {
        return _facades.TryGetValue(year, out var facade) ? facade : null;
    }

    public bool HasFacade(int year)
    {
        return _facades.ContainsKey(year);
    }

    public IEnumerable<int> GetAvailableYears()
    {
        return _facades.Keys.OrderBy(y => y);
    }

    public IEnumerable<int> GetSupportedDays(int year)
    {
        return _supportedDays.TryGetValue(year, out var days)
            ? days.OrderBy(d => d)
            : Enumerable.Empty<int>();
    }
}
