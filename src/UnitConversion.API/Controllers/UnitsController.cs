using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.API.Controllers;

/// <summary>
/// Browse the catalogue of available units and categories.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public sealed class UnitsController : ControllerBase
{
    private readonly IUnitRepository _repository;

    public UnitsController(IUnitRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// List all supported measurement categories.
    /// </summary>
    /// <returns>An array of category names (strings).</returns>
    /// <response code="200">Returns the list of categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        var categories = _repository.GetCategories()
                                    .Select(c => c.ToString())
                                    .ToList();
        return Ok(categories);
    }

    /// <summary>
    /// List all available units, optionally filtered by category.
    /// </summary>
    /// <param name="category">
    /// Optional. One of: Length, Temperature, Weight, Area, Volume, Speed, Pressure, Energy.
    /// </param>
    /// <returns>An array of unit descriptors.</returns>
    /// <response code="200">Returns the list of units.</response>
    /// <response code="400">The supplied category name is not recognised.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UnitResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult GetUnits([FromQuery] string? category = null)
    {
        IEnumerable<Core.Entities.UnitDefinition> units;

        if (category is not null)
        {
            if (!Enum.TryParse<MeasurementCategory>(category, ignoreCase: true, out var parsed))
            {
                return BadRequest(new ErrorResponse
                {
                    Code    = "UNKNOWN_CATEGORY",
                    Message = $"Unknown category '{category}'. " +
                              $"Valid values: {string.Join(", ", Enum.GetNames<MeasurementCategory>())}."
                });
            }
            units = _repository.GetByCategory(parsed);
        }
        else
        {
            units = _repository.GetAll();
        }

        var response = units.Select(MapUnit).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get details for a specific unit by its code or alias.
    /// </summary>
    /// <param name="code">Unit code or alias, e.g. "m", "metre", "celsius".</param>
    /// <returns>The unit descriptor.</returns>
    /// <response code="200">Returns the unit.</response>
    /// <response code="404">The unit code was not found.</response>
    [HttpGet("{code}")]
    [ProducesResponseType(typeof(UnitResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult GetUnit(string code)
    {
        var unit = _repository.FindByCode(code);
        if (unit is null)
        {
            return NotFound(new ErrorResponse
            {
                Code    = "UNIT_NOT_FOUND",
                Message = $"Unit '{code}' was not found. Use GET /api/v1/units to see all available units."
            });
        }

        return Ok(MapUnit(unit));
    }

    private static UnitResponse MapUnit(Core.Entities.UnitDefinition u) => new()
    {
        Code       = u.Code,
        Name       = u.Name,
        PluralName = u.PluralName ?? u.Name + "s",
        Category   = u.Category.ToString(),
        Aliases    = u.Aliases
    };
}
