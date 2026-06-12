# Unit Conversion API

A production-ready ASP.NET Core 9 Web API for converting numerical values between units of measurement.

---

## Features

| Category    | Example units                                           |
|-------------|--------------------------------------------------------|
| Length      | m, km, cm, mm, mi, yd, ft, in, nm, nmi                |
| Temperature | Celsius, Fahrenheit, Kelvin, Rankine                   |
| Weight/Mass | kg, g, mg, t (metric), lb, oz, st, short ton          |
| Area        | m², km², cm², ft², in², mi², ha, ac                   |
| Volume      | L, mL, m³, cm³, US gal, qt, pt, fl oz, tbsp, tsp     |
| Speed       | m/s, km/h, mph, knots, ft/s                           |
| Pressure    | Pa, kPa, MPa, bar, atm, psi, mmHg/Torr               |
| Energy      | J, kJ, MJ, cal, kcal, Wh, kWh, BTU, eV              |

All unit codes and aliases are case-insensitive (e.g. `"celsius"`, `"°c"`, `"DEGC"` all work).

---

## Running locally

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Option A — dotnet CLI (fastest)

```bash
git clone <repo-url>
cd UnitConversionApi

dotnet run --project src/UnitConversion.API
```

The API will start at **http://localhost:5000**.  
Open **http://localhost:5000/scalar** for the interactive API explorer.

### Option B — Docker

```bash
docker compose up --build
```

The API will be available at **http://localhost:8080**.

### Running tests

```bash
dotnet test
```

---

## API Reference

### Convert a value — POST

```
POST /api/v1/conversions
Content-Type: application/json

{
  "value": 100,
  "from": "c",
  "to": "f"
}
```

**Response 200**

```json
{
  "inputValue": 100,
  "fromUnit": "c",
  "fromUnitName": "Celsius",
  "outputValue": 212.0,
  "outputValueRounded": 212.0,
  "toUnit": "f",
  "toUnitName": "Fahrenheit",
  "category": "Temperature"
}
```

### Convert a value — GET (convenience)

```
GET /api/v1/conversions?value=5&from=km&to=mi
```

### Browse available units

```
GET /api/v1/units                         # all units
GET /api/v1/units?category=Temperature   # filtered by category
GET /api/v1/units/celsius                # single unit by code or alias
GET /api/v1/units/categories             # list all categories
```

### Health check

```
GET /health
```

---

## Project structure

```
UnitConversionApi/
├── src/
│   ├── UnitConversion.Core/            # Domain entities, interfaces, enums
│   │   ├── Entities/                   #   UnitDefinition, ConversionResult
│   │   ├── Interfaces/                 #   IUnitRepository, IConversionService
│   │   └── Enums/                      #   MeasurementCategory
│   ├── UnitConversion.Infrastructure/  # Implementations
│   │   ├── Repositories/               #   InMemoryUnitRepository (all unit data)
│   │   └── Services/                   #   ConversionService
│   └── UnitConversion.API/             # ASP.NET Core Web API
│       ├── Controllers/                #   ConversionsController, UnitsController
│       ├── Models/                     #   Request/response DTOs
│       ├── Middleware/                 #   GlobalExceptionMiddleware
│       └── Extensions/                 #   DI registration helpers
└── tests/
    ├── UnitConversion.Core.Tests/      # Unit tests (xUnit + FluentAssertions)
    └── UnitConversion.API.Tests/       # Integration tests (WebApplicationFactory)
```

---

## Design decisions & trade-offs

### Base-unit conversion strategy

All conversions use a two-step *hub-and-spoke* approach:

```
value (from unit) → base unit → value (to unit)
```

Each category has one designated base unit (metre, Kelvin, kilogram, etc.). Adding a new unit requires only specifying its relationship to the base unit — not to every other unit in the category. This keeps the data `O(n)` instead of `O(n²)`.

### Non-linear scales (temperature)

Linear units use a simple `ToBaseFactor` multiplier. Temperature units use custom `ToBaseFn` / `FromBaseFn` lambdas because their scales involve offsets (e.g. `°C + 273.15 = K`). The `UnitDefinition` entity supports both strategies; the conversion service doesn't need to know which is used.

### Alias resolution

Unit codes can be looked up by canonical code (`"m"`) or any registered alias (`"metre"`, `"meters"`). All lookups are normalised to lower-case in a pre-built dictionary at startup, making every lookup O(1) with no per-request allocation.

### Architecture layers

| Layer | Responsibility |
|---|---|
| **Core** | Pure domain types and interfaces. No framework dependencies. Easy to unit test. |
| **Infrastructure** | Implements Core interfaces. Owns the unit registry and conversion logic. |
| **API** | HTTP concerns only — routing, serialisation, OpenAPI docs, error formatting. |

This separation means the conversion logic can be reused by other hosts (CLI, gRPC, background service) without any changes.

### Scalability to hundreds of units

The current in-memory registry can comfortably hold thousands of units. When persistence becomes a requirement, only `InMemoryUnitRepository` needs to be replaced with a database-backed implementation — the interface (`IUnitRepository`) and all other code remain unchanged.

### Error handling

A single `GlobalExceptionMiddleware` converts unhandled `ArgumentException` into `400 Bad Request` responses with a consistent `{ code, message }` JSON envelope. Controllers only handle the happy path.

### API versioning

Routes are versioned (`/api/v1/…`) using `Asp.Versioning`. Breaking changes can be introduced in `v2` without affecting existing callers.

### OpenAPI / interactive docs

In Development mode, [Scalar](https://scalar.com/) provides a modern interactive API explorer at `/scalar`.

---

## Adding a new unit

Open `InMemoryUnitRepository.cs` and add an entry to the `BuildUnits()` list:

```csharp
new() {
    Code       = "ly",
    Name       = "Light-Year",
    PluralName = "Light-Years",
    Aliases    = ["light year", "light years"],
    Category   = MeasurementCategory.Length,
    ToBaseFactor = 9.461e15   // metres
}
```

No other code changes are required.

## Adding a new category

1. Add the value to `MeasurementCategory` enum.
2. Add units for the new category to `InMemoryUnitRepository`.
3. That's it — the controllers, service, and tests all pick it up automatically.
