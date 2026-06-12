using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;

namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Read-only access to the unit registry.
/// </summary>
public interface IUnitRepository
{
    /// <summary>Returns the unit matching <paramref name="code"/> (case-insensitive), or null.</summary>
    UnitDefinition? FindByCode(string code);

    /// <summary>Returns all units belonging to <paramref name="category"/>.</summary>
    IReadOnlyList<UnitDefinition> GetByCategory(MeasurementCategory category);

    /// <summary>Returns all registered units across all categories.</summary>
    IReadOnlyList<UnitDefinition> GetAll();

    /// <summary>Returns all distinct categories that have at least one unit registered.</summary>
    IReadOnlyList<MeasurementCategory> GetCategories();
}

/// <summary>
/// Performs unit-to-unit conversions.
/// </summary>
public interface IConversionService
{
    /// <summary>
    /// Converts <paramref name="value"/> from <paramref name="fromCode"/> to <paramref name="toCode"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when a unit code is not recognised or units are incompatible.</exception>
    ConversionResult Convert(double value, string fromCode, string toCode);
}
