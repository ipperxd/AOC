using System.Collections.Generic;

namespace AOC.Interface;

/// <summary>
/// Option D - Strategy Pattern + Factory Pattern
/// Provides access to year-specific puzzle solvers (IAocFacade implementations)
/// without the controller needing to know which concrete types exist.
/// Adding a new year requires no changes here - the factory discovers implementations
/// automatically via assembly scanning.
/// </summary>
public interface IAocFacadeFactory
{
    /// <summary>Returns the facade for the given year, or null if not found.</summary>
    IAocFacade? GetFacade(int year);

    /// <summary>Returns true if a facade is registered for the given year.</summary>
    bool HasFacade(int year);

    /// <summary>Returns all years that have a registered facade.</summary>
    IEnumerable<int> GetAvailableYears();

    /// <summary>Returns the day numbers supported by the facade for the given year.</summary>
    IEnumerable<int> GetSupportedDays(int year);
}
