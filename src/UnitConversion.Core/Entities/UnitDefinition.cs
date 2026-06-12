using UnitConversion.Core.Enums;

namespace UnitConversion.Core.Entities;

/// <summary>
/// Represents a unit of measurement within a category.
/// All units within a category share a common "base unit".
/// Conversion is done by converting to the base unit first, then to the target unit.
/// </summary>
public sealed class UnitDefinition
{
    /// <summary>
    /// Unique identifier / symbol for this unit (e.g. "m", "ft", "celsius").
    /// Case-insensitive lookups should normalise to lower-case before comparing.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>Human-readable name, e.g. "Meter".</summary>
    public required string Name { get; init; }

    /// <summary>Optional plural form, e.g. "Meters". Defaults to Name + "s" when null.</summary>
    public string? PluralName { get; init; }

    /// <summary>Common aliases that callers may use (e.g. "metre", "meters").</summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];

    /// <summary>Category this unit belongs to.</summary>
    public required MeasurementCategory Category { get; init; }

    /// <summary>
    /// Factor to multiply a value of this unit by to reach the category's base unit.
    /// Not used for temperature — see <see cref="ToBaseFn"/> / <see cref="FromBaseFn"/>.
    /// </summary>
    public double? ToBaseFactor { get; init; }

    /// <summary>
    /// Optional custom function: converts a value in THIS unit → base unit.
    /// Takes precedence over <see cref="ToBaseFactor"/> when set.
    /// Required for non-linear scales (e.g. temperature).
    /// </summary>
    public Func<double, double>? ToBaseFn { get; init; }

    /// <summary>
    /// Optional custom function: converts a value in the base unit → THIS unit.
    /// Takes precedence over <see cref="ToBaseFactor"/> when set.
    /// Required for non-linear scales (e.g. temperature).
    /// </summary>
    public Func<double, double>? FromBaseFn { get; init; }

    /// <summary>Converts a value expressed in this unit to the category base unit.</summary>
    public double ToBase(double value)
    {
        if (ToBaseFn is not null) return ToBaseFn(value);
        if (ToBaseFactor is not null) return value * ToBaseFactor.Value;
        throw new InvalidOperationException(
            $"Unit '{Code}' has no conversion function or factor defined.");
    }

    /// <summary>Converts a value expressed in the category base unit back to this unit.</summary>
    public double FromBase(double baseValue)
    {
        if (FromBaseFn is not null) return FromBaseFn(baseValue);
        if (ToBaseFactor is not null) return baseValue / ToBaseFactor.Value;
        throw new InvalidOperationException(
            $"Unit '{Code}' has no inverse conversion function or factor defined.");
    }
}
