using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.API.Controllers;

/// <summary>
/// Performs unit-to-unit conversions.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public sealed class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionsController(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    /// <summary>
    /// Convert a value from one unit to another.
    /// </summary>
    /// <remarks>
    /// The `from` and `to` fields accept unit codes **or** any recognised alias.
    /// For example, all of the following refer to Celsius: `c`, `celsius`, `°c`, `centigrade`, `degc`.
    ///
    /// Sample request:
    ///
    ///     POST /api/v1/conversions
    ///     {
    ///       "value": 100,
    ///       "from": "c",
    ///       "to": "f"
    ///     }
    ///
    /// </remarks>
    /// <param name="request">The conversion parameters.</param>
    /// <returns>The converted value and metadata.</returns>
    /// <response code="200">Conversion succeeded.</response>
    /// <response code="400">One of the unit codes is unknown, or the units belong to different categories.</response>
    /// <response code="422">Validation failed (e.g. empty unit code).</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConvertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse),   StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse),   StatusCodes.Status422UnprocessableEntity)]
    public IActionResult Convert([FromBody] ConvertRequest request)
    {
        var result = _conversionService.Convert(request.Value, request.From, request.To);

        return Ok(new ConvertResponse
        {
            InputValue         = result.InputValue,
            FromUnit           = result.FromUnit,
            FromUnitName       = result.FromUnitName,
            OutputValue        = result.OutputValue,
            OutputValueRounded = result.OutputValueRounded,
            ToUnit             = result.ToUnit,
            ToUnitName         = result.ToUnitName,
            Category           = result.Category
        });
    }

    /// <summary>
    /// Convenience GET endpoint — convert a value via query string parameters.
    /// </summary>
    /// <remarks>
    /// Useful for quick manual tests or simple browser-based integrations.
    ///
    /// Example: `GET /api/v1/conversions?value=5&amp;from=km&amp;to=mi`
    /// </remarks>
    /// <param name="value">The numeric value to convert.</param>
    /// <param name="from">The source unit code or alias.</param>
    /// <param name="to">The target unit code or alias.</param>
    /// <returns>The converted value and metadata.</returns>
    /// <response code="200">Conversion succeeded.</response>
    /// <response code="400">Invalid unit codes or incompatible categories.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ConvertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse),   StatusCodes.Status400BadRequest)]
    public IActionResult ConvertGet(
        [FromQuery] double value,
        [FromQuery] string from,
        [FromQuery] string to)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
        {
            return BadRequest(new ErrorResponse
            {
                Code    = "MISSING_PARAMETER",
                Message = "Query parameters 'from' and 'to' are required."
            });
        }

        var result = _conversionService.Convert(value, from, to);

        return Ok(new ConvertResponse
        {
            InputValue         = result.InputValue,
            FromUnit           = result.FromUnit,
            FromUnitName       = result.FromUnitName,
            OutputValue        = result.OutputValue,
            OutputValueRounded = result.OutputValueRounded,
            ToUnit             = result.ToUnit,
            ToUnitName         = result.ToUnitName,
            Category           = result.Category
        });
    }
}
