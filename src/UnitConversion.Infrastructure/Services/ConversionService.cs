using UnitConversion.Core.Entities;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Infrastructure.Services;

/// <summary>
/// Converts values between units using a two-step process:
///   value (from unit) → base unit → value (to unit)
///
/// This approach means adding a new unit only requires knowing
/// its relationship to the category's base unit, not to every
/// other unit in the category (O(n) instead of O(n²) definitions).
/// </summary>
public sealed class ConversionService : IConversionService
{
    private readonly IUnitRepository _repository;

    public ConversionService(IUnitRepository repository)
    {
        _repository = repository;
    }

    public ConversionResult Convert(double value, string fromCode, string toCode)
    {
        if (string.IsNullOrWhiteSpace(fromCode))
            throw new ArgumentException("Source unit code must not be empty.", nameof(fromCode));
        if (string.IsNullOrWhiteSpace(toCode))
            throw new ArgumentException("Target unit code must not be empty.", nameof(toCode));

        var fromUnit = _repository.FindByCode(fromCode)
            ?? throw new ArgumentException($"Unknown unit: '{fromCode}'.", nameof(fromCode));

        var toUnit = _repository.FindByCode(toCode)
            ?? throw new ArgumentException($"Unknown unit: '{toCode}'.", nameof(toCode));

        if (fromUnit.Category != toUnit.Category)
            throw new ArgumentException(
                $"Cannot convert between '{fromUnit.Name}' ({fromUnit.Category}) " +
                $"and '{toUnit.Name}' ({toUnit.Category}). Units must belong to the same category.");

        // Two-step conversion via the base unit
        var baseValue  = fromUnit.ToBase(value);
        var outputValue = toUnit.FromBase(baseValue);

        return new ConversionResult
        {
            InputValue   = value,
            FromUnit     = fromUnit.Code,
            FromUnitName = fromUnit.Name,
            OutputValue  = outputValue,
            ToUnit       = toUnit.Code,
            ToUnitName   = toUnit.Name,
            Category     = fromUnit.Category.ToString()
        };
    }
}
