# ── Stage 1: build & test ─────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /repo

# Restore dependencies first (layer cache)
COPY UnitConversionApi.sln .
COPY src/UnitConversion.Core/UnitConversion.Core.csproj             src/UnitConversion.Core/
COPY src/UnitConversion.Infrastructure/UnitConversion.Infrastructure.csproj src/UnitConversion.Infrastructure/
COPY src/UnitConversion.API/UnitConversion.API.csproj               src/UnitConversion.API/
COPY tests/UnitConversion.Core.Tests/UnitConversion.Core.Tests.csproj      tests/UnitConversion.Core.Tests/
COPY tests/UnitConversion.API.Tests/UnitConversion.API.Tests.csproj        tests/UnitConversion.API.Tests/

RUN dotnet restore

# Copy source and build
COPY . .
RUN dotnet build --no-restore -c Release

# Run tests
RUN dotnet test --no-build -c Release --logger "console;verbosity=normal"

# Publish
RUN dotnet publish src/UnitConversion.API/UnitConversion.API.csproj \
    --no-build -c Release -o /app/publish

# ── Stage 2: runtime image ────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --retries=3 \
  CMD wget -qO- http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "UnitConversion.API.dll"]
