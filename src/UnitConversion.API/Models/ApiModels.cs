using System.ComponentModel.DataAnnotations;

namespace UnitConversion.API.Models;

// ── Request ────────────────────────────────────────────────────────────────────

/// <summary>
/// Payload for a conversion request supplied via the request body.
/// </summary>
public sealed class ConvertRequest
{
    /// <summary>
    /// The numeric value to convert.
    /// </summary>
    /// <example>100</example>
    [Required]
    public double Value { get; init; }

    /// <summary>
    /// The unit code (or alias) to convert FROM.
    /// Case-insensitive. Examples: "m", "km", "celsius", "°c", "lb".
    /// </summary>
    /// <example>c</example>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string From { get; init; }

    /// <summary>
    /// The unit code (or alias) to convert TO.
    /// Case-insensitive. Examples: "ft", "fahrenheit", "kg".
    /// </summary>
    /// <example>f</example>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string To { get; init; }
}

// ── Responses ──────────────────────────────────────────────────────────────────

/// <summary>Successful conversion response.</summary>
public sealed class ConvertResponse
{
    /// <summary>The original value submitted.</summary>
    /// <example>100</example>
    public double InputValue { get; init; }

    /// <summary>The source unit code.</summary>
    /// <example>c</example>
    public required string FromUnit { get; init; }

    /// <summary>The source unit display name.</summary>
    /// <example>Celsius</example>
    public required string FromUnitName { get; init; }

    /// <summary>The converted value (full precision).</summary>
    /// <example>212</example>
    public double OutputValue { get; init; }

    /// <summary>The converted value rounded to 6 decimal places.</summary>
    /// <example>212</example>
    public double OutputValueRounded { get; init; }

    /// <summary>The target unit code.</summary>
    /// <example>f</example>
    public required string ToUnit { get; init; }

    /// <summary>The target unit display name.</summary>
    /// <example>Fahrenheit</example>
    public required string ToUnitName { get; init; }

    /// <summary>The measurement category.</summary>
    /// <example>Temperature</example>
    public required string Category { get; init; }
}

/// <summary>A unit available for conversion.</summary>
public sealed class UnitResponse
{
    /// <summary>Canonical unit code.</summary>
    /// <example>m</example>
    public required string Code { get; init; }

    /// <summary>Human-readable name.</summary>
    /// <example>Meter</example>
    public required string Name { get; init; }

    /// <summary>Human-readable plural name.</summary>
    /// <example>Meters</example>
    public required string PluralName { get; init; }

    /// <summary>Measurement category.</summary>
    /// <example>Length</example>
    public required string Category { get; init; }

    /// <summary>Accepted aliases for this unit.</summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];
}

/// <summary>Standard error envelope returned on failure.</summary>
public sealed class ErrorResponse
{
    /// <summary>Short error code.</summary>
    /// <example>UNIT_NOT_FOUND</example>
    public required string Code { get; init; }

    /// <summary>Human-readable error message.</summary>
    /// <example>Unknown unit: 'xyz'.</example>
    public required string Message { get; init; }

    /// <summary>Optional field-level validation details.</summary>
    public IDictionary<string, string[]>? Errors { get; init; }
}
