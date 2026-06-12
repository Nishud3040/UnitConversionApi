using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace UnitConversion.API.Tests;

/// <summary>
/// Integration tests that spin up the full ASP.NET Core pipeline in-memory
/// using <see cref="WebApplicationFactory{TEntryPoint}"/>.
/// No network socket is opened; requests go through the HTTP pipeline directly.
/// </summary>
public sealed class ConversionsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public ConversionsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    // ── POST /api/v1/conversions ───────────────────────────────────────────────

    [Fact]
    public async Task Post_TemperatureConversion_Returns200WithCorrectResult()
    {
        var payload = new { value = 100, from = "c", to = "f" };

        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonObject>(_json);
        body!["outputValueRounded"]!.GetValue<double>().Should().BeApproximately(212.0, 0.001);
        body["category"]!.GetValue<string>().Should().Be("Temperature");
    }

    [Fact]
    public async Task Post_LengthConversion_Returns200()
    {
        var payload = new { value = 1, from = "km", to = "mi" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonObject>(_json);
        body!["outputValueRounded"]!.GetValue<double>().Should().BeApproximately(0.621371, 0.0001);
    }

    [Fact]
    public async Task Post_UnknownUnit_Returns400()
    {
        var payload = new { value = 1, from = "xyz", to = "m" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var body = await response.Content.ReadFromJsonAsync<JsonObject>(_json);
        body!["code"]!.GetValue<string>().Should().Be("INVALID_ARGUMENT");
    }

    [Fact]
    public async Task Post_IncompatibleCategories_Returns400()
    {
        var payload = new { value = 1, from = "m", to = "kg" };
        var response = await _client.PostAsJsonAsync("/api/v1/conversions", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ── GET /api/v1/conversions ────────────────────────────────────────────────

    [Fact]
    public async Task Get_WeightConversion_Returns200()
    {
        var response = await _client.GetAsync("/api/v1/conversions?value=1&from=kg&to=lb");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<JsonObject>(_json);
        body!["outputValueRounded"]!.GetValue<double>().Should().BeApproximately(2.20462, 0.0001);
    }

    [Fact]
    public async Task Get_MissingFromParam_Returns400()
    {
        var response = await _client.GetAsync("/api/v1/conversions?value=1&to=m");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

public sealed class UnitsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public UnitsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCategories_Returns200WithExpectedCategories()
    {
        var response = await _client.GetAsync("/api/v1/units/categories");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var categories = await response.Content.ReadFromJsonAsync<List<string>>(_json);
        categories.Should().Contain("Length")
                  .And.Contain("Temperature")
                  .And.Contain("Weight");
    }

    [Fact]
    public async Task GetUnits_NoFilter_ReturnsAllUnits()
    {
        var response = await _client.GetAsync("/api/v1/units");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var units = await response.Content.ReadFromJsonAsync<List<JsonObject>>(_json);
        units.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("Length")]
    [InlineData("length")]      // case-insensitive
    [InlineData("Temperature")]
    [InlineData("Weight")]
    public async Task GetUnits_WithValidCategory_ReturnsCategoryUnits(string category)
    {
        var response = await _client.GetAsync($"/api/v1/units?category={category}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var units = await response.Content.ReadFromJsonAsync<List<JsonObject>>(_json);
        units.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUnits_WithUnknownCategory_Returns400()
    {
        var response = await _client.GetAsync("/api/v1/units?category=unicorn");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("m")]
    [InlineData("celsius")]
    [InlineData("kg")]
    public async Task GetUnit_KnownCode_Returns200(string code)
    {
        var response = await _client.GetAsync($"/api/v1/units/{code}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUnit_UnknownCode_Returns404()
    {
        var response = await _client.GetAsync("/api/v1/units/notaunit");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task HealthEndpoint_Returns200()
    {
        var response = await _client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
