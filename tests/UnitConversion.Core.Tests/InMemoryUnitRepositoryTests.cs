using FluentAssertions;
using UnitConversion.Core.Enums;
using UnitConversion.Infrastructure.Repositories;
using Xunit;

namespace UnitConversion.Core.Tests;

public sealed class InMemoryUnitRepositoryTests
{
    private readonly InMemoryUnitRepository _sut = new();

    [Fact]
    public void GetAll_ReturnsAtLeastRequiredCategories()
    {
        var categories = _sut.GetCategories();
        categories.Should().Contain(MeasurementCategory.Length);
        categories.Should().Contain(MeasurementCategory.Temperature);
        categories.Should().Contain(MeasurementCategory.Weight);
    }

    [Theory]
    [InlineData("m")]
    [InlineData("M")]           // case-insensitive
    [InlineData("metre")]       // alias
    [InlineData("meters")]      // alias
    [InlineData("celsius")]     // alias for "c"
    [InlineData("°c")]          // symbol alias
    [InlineData("kg")]
    [InlineData("pounds")]
    public void FindByCode_KnownCodeOrAlias_ReturnsUnit(string code)
    {
        var unit = _sut.FindByCode(code);
        unit.Should().NotBeNull($"'{code}' should be resolvable");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("xyz_unknown")]
    public void FindByCode_UnknownOrEmpty_ReturnsNull(string? code)
    {
        var unit = _sut.FindByCode(code!);
        unit.Should().BeNull();
    }

    [Fact]
    public void GetByCategory_Length_ReturnsOnlyLengthUnits()
    {
        var units = _sut.GetByCategory(MeasurementCategory.Length);
        units.Should().NotBeEmpty();
        units.Should().OnlyContain(u => u.Category == MeasurementCategory.Length);
    }

    [Fact]
    public void GetAll_HasNoDuplicateCodes()
    {
        var codes = _sut.GetAll().Select(u => u.Code.ToLowerInvariant()).ToList();
        codes.Should().OnlyHaveUniqueItems("unit codes must be unique");
    }
}
