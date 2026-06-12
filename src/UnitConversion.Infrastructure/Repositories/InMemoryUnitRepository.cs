using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Infrastructure.Repositories;

/// <summary>
/// An in-memory store of all supported units.
///
/// Design notes
/// ─────────────
/// • Each category nominates one "base unit" (marked in comments).
///   All ToBaseFactor values are relative to that base unit.
/// • Temperature uses custom lambda functions because its scale is non-linear
///   (offset + ratio), making a simple multiplicative factor insufficient.
/// • Adding a new unit only requires adding an entry here — no other code changes.
/// • Alias support means callers can pass "metre", "meters", "m", etc. interchangeably.
/// </summary>
public sealed class InMemoryUnitRepository : IUnitRepository
{
    // ── All units, indexed by lower-case code ──────────────────────────────────
    private readonly Dictionary<string, UnitDefinition> _byCode;
    // Lower-case alias → canonical code
    private readonly Dictionary<string, string> _aliases;

    public InMemoryUnitRepository()
    {
        var units = BuildUnits();
        _byCode = units.ToDictionary(u => u.Code.ToLowerInvariant());

        _aliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var unit in units)
        {
            // Code itself is also a valid lookup key
            _aliases[unit.Code.ToLowerInvariant()] = unit.Code.ToLowerInvariant();
            foreach (var alias in unit.Aliases)
                _aliases[alias.ToLowerInvariant()] = unit.Code.ToLowerInvariant();
        }
    }

    // ── IUnitRepository ────────────────────────────────────────────────────────

    public UnitDefinition? FindByCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var key = code.Trim().ToLowerInvariant();
        if (_aliases.TryGetValue(key, out var canonical))
            return _byCode.GetValueOrDefault(canonical);
        return null;
    }

    public IReadOnlyList<UnitDefinition> GetByCategory(MeasurementCategory category) =>
        _byCode.Values.Where(u => u.Category == category).OrderBy(u => u.Name).ToList();

    public IReadOnlyList<UnitDefinition> GetAll() =>
        _byCode.Values.OrderBy(u => u.Category).ThenBy(u => u.Name).ToList();

    public IReadOnlyList<MeasurementCategory> GetCategories() =>
        _byCode.Values.Select(u => u.Category).Distinct().OrderBy(c => c.ToString()).ToList();

    // ── Unit definitions ───────────────────────────────────────────────────────

    private static List<UnitDefinition> BuildUnits() =>
    [
        // ── LENGTH  (base: metre) ──────────────────────────────────────────────
        new() { Code = "m",   Name = "Meter",      PluralName = "Meters",
                Aliases = ["metre", "metres", "meters"],
                Category = MeasurementCategory.Length, ToBaseFactor = 1.0 },

        new() { Code = "km",  Name = "Kilometer",  PluralName = "Kilometers",
                Aliases = ["kilometre", "kilometres", "kilometers"],
                Category = MeasurementCategory.Length, ToBaseFactor = 1_000.0 },

        new() { Code = "cm",  Name = "Centimeter", PluralName = "Centimeters",
                Aliases = ["centimetre", "centimetres", "centimeters"],
                Category = MeasurementCategory.Length, ToBaseFactor = 0.01 },

        new() { Code = "mm",  Name = "Millimeter", PluralName = "Millimeters",
                Aliases = ["millimetre", "millimetres", "millimeters"],
                Category = MeasurementCategory.Length, ToBaseFactor = 0.001 },

        new() { Code = "mi",  Name = "Mile",       PluralName = "Miles",
                Aliases = ["mile", "miles"],
                Category = MeasurementCategory.Length, ToBaseFactor = 1_609.344 },

        new() { Code = "yd",  Name = "Yard",       PluralName = "Yards",
                Aliases = ["yard", "yards"],
                Category = MeasurementCategory.Length, ToBaseFactor = 0.9144 },

        new() { Code = "ft",  Name = "Foot",       PluralName = "Feet",
                Aliases = ["foot", "feet"],
                Category = MeasurementCategory.Length, ToBaseFactor = 0.3048 },

        new() { Code = "in",  Name = "Inch",       PluralName = "Inches",
                Aliases = ["inch", "inches"],
                Category = MeasurementCategory.Length, ToBaseFactor = 0.0254 },

        new() { Code = "nm",  Name = "Nanometer",  PluralName = "Nanometers",
                Aliases = ["nanometre", "nanometres", "nanometers"],
                Category = MeasurementCategory.Length, ToBaseFactor = 1e-9 },

        new() { Code = "nmi", Name = "Nautical Mile", PluralName = "Nautical Miles",
                Aliases = ["nautical mile", "nautical miles"],
                Category = MeasurementCategory.Length, ToBaseFactor = 1_852.0 },

        // ── TEMPERATURE  (base: Kelvin — requires custom fns) ─────────────────
        new() { Code = "k",   Name = "Kelvin",
                Aliases = ["kelvin"],
                Category = MeasurementCategory.Temperature,
                ToBaseFn  = v => v,
                FromBaseFn = v => v },

        new() { Code = "c",   Name = "Celsius",
                Aliases = ["celsius", "centigrade", "°c", "degc"],
                Category = MeasurementCategory.Temperature,
                ToBaseFn  = v => v + 273.15,
                FromBaseFn = v => v - 273.15 },

        new() { Code = "f",   Name = "Fahrenheit",
                Aliases = ["fahrenheit", "°f", "degf"],
                Category = MeasurementCategory.Temperature,
                ToBaseFn  = v => (v - 32.0) * 5.0 / 9.0 + 273.15,
                FromBaseFn = v => (v - 273.15) * 9.0 / 5.0 + 32.0 },

        new() { Code = "r",   Name = "Rankine",
                Aliases = ["rankine", "°r", "degr"],
                Category = MeasurementCategory.Temperature,
                ToBaseFn  = v => v * 5.0 / 9.0,
                FromBaseFn = v => v * 9.0 / 5.0 },

        // ── WEIGHT / MASS  (base: kilogram) ───────────────────────────────────
        new() { Code = "kg",  Name = "Kilogram",   PluralName = "Kilograms",
                Aliases = ["kilogram", "kilograms"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 1.0 },

        new() { Code = "g",   Name = "Gram",       PluralName = "Grams",
                Aliases = ["gram", "grams"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 0.001 },

        new() { Code = "mg",  Name = "Milligram",  PluralName = "Milligrams",
                Aliases = ["milligram", "milligrams"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 1e-6 },

        new() { Code = "t",   Name = "Metric Ton", PluralName = "Metric Tons",
                Aliases = ["tonne", "tonnes", "metric ton", "metric tons"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 1_000.0 },

        new() { Code = "lb",  Name = "Pound",      PluralName = "Pounds",
                Aliases = ["pound", "pounds", "lbs"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 0.45359237 },

        new() { Code = "oz",  Name = "Ounce",      PluralName = "Ounces",
                Aliases = ["ounce", "ounces"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 0.028349523125 },

        new() { Code = "st",  Name = "Stone",      PluralName = "Stone",
                Aliases = ["stone"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 6.35029318 },

        new() { Code = "ton", Name = "Short Ton",  PluralName = "Short Tons",
                Aliases = ["short ton", "short tons", "us ton"],
                Category = MeasurementCategory.Weight, ToBaseFactor = 907.18474 },

        // ── AREA  (base: square metre) ────────────────────────────────────────
        new() { Code = "m2",   Name = "Square Meter",     PluralName = "Square Meters",
                Aliases = ["sq m", "square meter", "square meters", "square metre", "square metres"],
                Category = MeasurementCategory.Area, ToBaseFactor = 1.0 },

        new() { Code = "km2",  Name = "Square Kilometer", PluralName = "Square Kilometers",
                Aliases = ["sq km", "square kilometer", "square kilometers"],
                Category = MeasurementCategory.Area, ToBaseFactor = 1_000_000.0 },

        new() { Code = "cm2",  Name = "Square Centimeter",PluralName = "Square Centimeters",
                Aliases = ["sq cm"],
                Category = MeasurementCategory.Area, ToBaseFactor = 0.0001 },

        new() { Code = "ft2",  Name = "Square Foot",      PluralName = "Square Feet",
                Aliases = ["sq ft", "square foot", "square feet"],
                Category = MeasurementCategory.Area, ToBaseFactor = 0.09290304 },

        new() { Code = "in2",  Name = "Square Inch",      PluralName = "Square Inches",
                Aliases = ["sq in", "square inch", "square inches"],
                Category = MeasurementCategory.Area, ToBaseFactor = 0.00064516 },

        new() { Code = "mi2",  Name = "Square Mile",      PluralName = "Square Miles",
                Aliases = ["sq mi", "square mile", "square miles"],
                Category = MeasurementCategory.Area, ToBaseFactor = 2_589_988.110336 },

        new() { Code = "ha",   Name = "Hectare",           PluralName = "Hectares",
                Aliases = ["hectare", "hectares"],
                Category = MeasurementCategory.Area, ToBaseFactor = 10_000.0 },

        new() { Code = "ac",   Name = "Acre",              PluralName = "Acres",
                Aliases = ["acre", "acres"],
                Category = MeasurementCategory.Area, ToBaseFactor = 4_046.8564224 },

        // ── VOLUME  (base: litre) ─────────────────────────────────────────────
        new() { Code = "l",    Name = "Litre",     PluralName = "Litres",
                Aliases = ["liter", "liters", "litre", "litres"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 1.0 },

        new() { Code = "ml",   Name = "Millilitre",PluralName = "Millilitres",
                Aliases = ["milliliter", "milliliters", "millilitre", "millilitres"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.001 },

        new() { Code = "m3",   Name = "Cubic Meter",PluralName = "Cubic Meters",
                Aliases = ["cubic meter", "cubic meters", "cubic metre", "cubic metres"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 1_000.0 },

        new() { Code = "cm3",  Name = "Cubic Centimeter", PluralName = "Cubic Centimeters",
                Aliases = ["cc", "cubic centimeter", "cubic centimeters"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.001 },

        new() { Code = "gal",  Name = "US Gallon", PluralName = "US Gallons",
                Aliases = ["gallon", "gallons", "us gallon", "us gallons"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 3.785411784 },

        new() { Code = "qt",   Name = "US Quart",  PluralName = "US Quarts",
                Aliases = ["quart", "quarts"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.946352946 },

        new() { Code = "pt",   Name = "US Pint",   PluralName = "US Pints",
                Aliases = ["pint", "pints"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.473176473 },

        new() { Code = "floz", Name = "Fluid Ounce", PluralName = "Fluid Ounces",
                Aliases = ["fl oz", "fluid ounce", "fluid ounces"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.0295735296 },

        new() { Code = "tbsp", Name = "Tablespoon", PluralName = "Tablespoons",
                Aliases = ["tablespoon", "tablespoons"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.0147867648 },

        new() { Code = "tsp",  Name = "Teaspoon",   PluralName = "Teaspoons",
                Aliases = ["teaspoon", "teaspoons"],
                Category = MeasurementCategory.Volume, ToBaseFactor = 0.00492892159 },

        // ── SPEED  (base: metres per second) ─────────────────────────────────
        new() { Code = "mps",  Name = "Meter per Second",   PluralName = "Meters per Second",
                Aliases = ["m/s", "meter per second", "metres per second"],
                Category = MeasurementCategory.Speed, ToBaseFactor = 1.0 },

        new() { Code = "kph",  Name = "Kilometer per Hour", PluralName = "Kilometers per Hour",
                Aliases = ["km/h", "kmh", "kilometer per hour", "kilometres per hour"],
                Category = MeasurementCategory.Speed, ToBaseFactor = 1.0 / 3.6 },

        new() { Code = "mph",  Name = "Mile per Hour",      PluralName = "Miles per Hour",
                Aliases = ["mi/h", "miles per hour"],
                Category = MeasurementCategory.Speed, ToBaseFactor = 0.44704 },

        new() { Code = "kt",   Name = "Knot",               PluralName = "Knots",
                Aliases = ["knot", "knots", "kn"],
                Category = MeasurementCategory.Speed, ToBaseFactor = 0.514444 },

        new() { Code = "fps",  Name = "Foot per Second",    PluralName = "Feet per Second",
                Aliases = ["ft/s", "feet per second"],
                Category = MeasurementCategory.Speed, ToBaseFactor = 0.3048 },

        // ── PRESSURE  (base: pascal) ──────────────────────────────────────────
        new() { Code = "pa",   Name = "Pascal",     PluralName = "Pascals",
                Aliases = ["pascal", "pascals"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 1.0 },

        new() { Code = "kpa",  Name = "Kilopascal", PluralName = "Kilopascals",
                Aliases = ["kilopascal", "kilopascals"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 1_000.0 },

        new() { Code = "mpa",  Name = "Megapascal", PluralName = "Megapascals",
                Aliases = ["megapascal", "megapascals"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 1_000_000.0 },

        new() { Code = "bar",  Name = "Bar",        PluralName = "Bars",
                Aliases = ["bar", "bars"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 100_000.0 },

        new() { Code = "atm",  Name = "Atmosphere", PluralName = "Atmospheres",
                Aliases = ["atmosphere", "atmospheres", "standard atmosphere"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 101_325.0 },

        new() { Code = "psi",  Name = "Pound per Square Inch", PluralName = "Pounds per Square Inch",
                Aliases = ["pound per square inch", "lbf/in2"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 6_894.757 },

        new() { Code = "mmhg", Name = "Millimeter of Mercury", PluralName = "Millimeters of Mercury",
                Aliases = ["torr", "mm hg", "millimeter of mercury"],
                Category = MeasurementCategory.Pressure, ToBaseFactor = 133.322 },

        // ── ENERGY  (base: joule) ─────────────────────────────────────────────
        new() { Code = "j",    Name = "Joule",      PluralName = "Joules",
                Aliases = ["joule", "joules"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 1.0 },

        new() { Code = "kj",   Name = "Kilojoule",  PluralName = "Kilojoules",
                Aliases = ["kilojoule", "kilojoules"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 1_000.0 },

        new() { Code = "mj",   Name = "Megajoule",  PluralName = "Megajoules",
                Aliases = ["megajoule", "megajoules"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 1_000_000.0 },

        new() { Code = "cal",  Name = "Calorie",    PluralName = "Calories",
                Aliases = ["calorie", "calories", "small calorie"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 4.184 },

        new() { Code = "kcal", Name = "Kilocalorie", PluralName = "Kilocalories",
                Aliases = ["kilocalorie", "kilocalories", "food calorie", "large calorie"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 4_184.0 },

        new() { Code = "wh",   Name = "Watt-Hour",  PluralName = "Watt-Hours",
                Aliases = ["watt hour", "watt-hour", "watt hours"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 3_600.0 },

        new() { Code = "kwh",  Name = "Kilowatt-Hour", PluralName = "Kilowatt-Hours",
                Aliases = ["kilowatt hour", "kilowatt-hour", "kilowatt hours"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 3_600_000.0 },

        new() { Code = "btu",  Name = "British Thermal Unit", PluralName = "British Thermal Units",
                Aliases = ["british thermal unit", "british thermal units"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 1_055.06 },

        new() { Code = "ev",   Name = "Electronvolt", PluralName = "Electronvolts",
                Aliases = ["electronvolt", "electronvolts"],
                Category = MeasurementCategory.Energy, ToBaseFactor = 1.602176634e-19 },
    ];
}
