using FluentAssertions;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Infrastructure.Services;
using Xunit;

namespace UnitConversion.Core.Tests;

/// <summary>
/// Unit tests for <see cref="ConversionService"/>.
/// Uses the real <see cref="InMemoryUnitRepository"/> so tests also validate
/// that conversion factors are correct.
/// </summary>
public sealed class ConversionServiceTests
{
    private readonly ConversionService _sut;

    public ConversionServiceTests()
    {
        var repo = new InMemoryUnitRepository();
        _sut = new ConversionService(repo);
    }

    // ── Length ─────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,     "m",  "ft",  3.28084)]
    [InlineData(1,     "km", "mi",  0.621371)]
    [InlineData(100,   "cm", "m",   1.0)]
    [InlineData(1,     "mi", "km",  1.609344)]
    [InlineData(12,    "in", "ft",  1.0)]
    [InlineData(1,     "yd", "ft",  3.0)]
    public void Convert_Length_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
    }

    // ── Temperature ────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0,    "c", "f",  32.0)]
    [InlineData(100,  "c", "f",  212.0)]
    [InlineData(32,   "f", "c",  0.0)]
    [InlineData(212,  "f", "c",  100.0)]
    [InlineData(0,    "c", "k",  273.15)]
    [InlineData(0,    "k", "c",  -273.15)]
    [InlineData(-40,  "c", "f",  -40.0)]   // famous cross-over point
    public void Convert_Temperature_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
    }

    // ── Weight ─────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,    "kg",  "lb",  2.20462)]
    [InlineData(1,    "lb",  "kg",  0.453592)]
    [InlineData(1000, "g",   "kg",  1.0)]
    [InlineData(1,    "t",   "kg",  1000.0)]
    [InlineData(16,   "oz",  "lb",  1.0)]
    public void Convert_Weight_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 0.0001);
    }

    // ── Alias resolution ───────────────────────────────────────────────────────

    [Theory]
    [InlineData("celsius",    "fahrenheit")]
    [InlineData("°c",         "°f")]
    [InlineData("centigrade", "degf")]
    [InlineData("meters",     "feet")]
    [InlineData("kilometres", "miles")]
    [InlineData("pounds",     "kilograms")]
    public void Convert_WithAliases_ResolvesCorrectly(string from, string to)
    {
        var act = () => _sut.Convert(100, from, to);
        act.Should().NotThrow();
    }

    // ── Conversions returning full precision ───────────────────────────────────

    [Fact]
    public void Convert_SameUnit_ReturnsInputValue()
    {
        var result = _sut.Convert(42.5, "m", "m");
        result.OutputValue.Should().BeApproximately(42.5, precision: 0.000001);
    }

    // ── Validation ─────────────────────────────────────────────────────────────

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(1, "xyz", "m");
        act.Should().Throw<ArgumentException>().WithMessage("*xyz*");
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(1, "m", "xyz");
        act.Should().Throw<ArgumentException>().WithMessage("*xyz*");
    }

    [Fact]
    public void Convert_IncompatibleCategories_ThrowsArgumentException()
    {
        // Length → Weight makes no sense
        var act = () => _sut.Convert(1, "m", "kg");
        act.Should().Throw<ArgumentException>()
           .WithMessage("*cannot convert*", because: "incompatible categories should be clearly reported");
    }

    [Theory]
    [InlineData("",  "m")]
    [InlineData("m", "")]
    [InlineData("",  "")]
    public void Convert_EmptyUnitCode_ThrowsArgumentException(string from, string to)
    {
        var act = () => _sut.Convert(1, from, to);
        act.Should().Throw<ArgumentException>();
    }

    // ── ConversionResult metadata ──────────────────────────────────────────────

    [Fact]
    public void Convert_ReturnsCorrectMetadata()
    {
        var result = _sut.Convert(100, "c", "f");

        result.InputValue.Should().Be(100);
        result.FromUnit.Should().Be("c");
        result.FromUnitName.Should().Be("Celsius");
        result.ToUnit.Should().Be("f");
        result.ToUnitName.Should().Be("Fahrenheit");
        result.Category.Should().Be("Temperature");
    }

    [Fact]
    public void Convert_OutputValueRounded_HasAtMostSixDecimalPlaces()
    {
        // pi meters to feet will produce many decimal places
        var result = _sut.Convert(Math.PI, "m", "ft");
        var decimalPart = result.OutputValueRounded.ToString("R")
                                .Split('.').ElementAtOrDefault(1) ?? "";
        decimalPart.Length.Should().BeLessOrEqualTo(6);
    }
}
