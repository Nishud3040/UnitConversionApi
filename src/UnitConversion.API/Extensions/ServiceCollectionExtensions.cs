using UnitConversion.Core.Interfaces;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Infrastructure.Services;

namespace UnitConversion.API.Extensions;

/// <summary>
/// Extension methods to keep Program.cs concise.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all application services required by the Unit Conversion API.
    /// </summary>
    public static IServiceCollection AddUnitConversionServices(this IServiceCollection services)
    {
        // Repository is registered as a Singleton because it holds an immutable,
        // pre-built dictionary — no per-request state, cheap to share.
        services.AddSingleton<IUnitRepository, InMemoryUnitRepository>();

        // ConversionService is stateless; Singleton is fine but Scoped is equally valid.
        services.AddSingleton<IConversionService, ConversionService>();

        return services;
    }
}
