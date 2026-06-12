namespace UnitConversion.Core.Entities;

/// <summary>
/// The outcome of a successful unit conversion.
/// </summary>
public sealed class ConversionResult
{
    public required double InputValue { get; init; }
    public required string FromUnit { get; init; }
    public required string FromUnitName { get; init; }
    public required double OutputValue { get; init; }
    public required string ToUnit { get; init; }
    public required string ToUnitName { get; init; }
    public required string Category { get; init; }

    /// <summary>
    /// Rounded output value for display purposes (6 significant figures).
    /// </summary>
    public double OutputValueRounded => Math.Round(OutputValue, 6);
}
