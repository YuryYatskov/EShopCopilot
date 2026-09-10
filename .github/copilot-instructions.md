# Copilot instructions for EShopCopilot

## Repository overview

This repository is a .NET 10 / Aspire 13 e-commerce sample. The solution is in `src/EShop.sln` and is composed of:

- `EShop.AppHost`: Aspire orchestrator. It starts the API as `apiservice`, the Blazor frontend as `webfrontend`, exposes the frontend externally, and makes the frontend wait for the API health check.
- `EShop.ApiService`: ASP.NET Core Minimal API. `Program.cs` registers shared service defaults, OpenAPI in development, the singleton `ProductService`, default health endpoints, and product routes.
- `EShop.Web`: Blazor Server frontend using interactive server rendering. It currently contains the default home page and layout/navigation shell.
- `EShop.ServiceDefaults`: shared Aspire configuration referenced by both executable services. It configures service discovery, standard HTTP resilience, health checks, and OpenTelemetry metrics/tracing/logging.

The current product flow is intentionally simple: `ProductEndpoints` maps `/api/products` CRUD routes, delegates to the singleton `ProductService`, and `ProductService` stores seeded products in an in-memory list. The service clones products on reads and writes and protects the list with a `Lock`; this preserves the process-local store while avoiding callers mutating the internal objects. A restart resets all product changes.

## Build, run, and validation commands

Run commands from the repository root:

```powershell
# Restore/build the complete solution
dotnet build .\src\EShop.sln

# Start the complete distributed application with Aspire CLI
aspire run --project .\src\EShop.AppHost\EShop.AppHost.csproj

# Alternative .NET project entry point for the Aspire AppHost
dotnet run --project .\src\EShop.AppHost

# Run only the API
dotnet run --project .\src\EShop.ApiService

# Run only the Blazor frontend
dotnet run --project .\src\EShop.Web
```

There are currently no test projects or configured lint/format commands. `dotnet test .\src\EShop.sln` is therefore a no-op until tests are added. Once a test project exists, run the full suite with `dotnet test <path-to-test-project>` and a single test with:

```powershell
dotnet test <path-to-test-project> --filter "FullyQualifiedName~Namespace.TestClass.TestMethod"
```

The API includes request examples in `src/EShop.ApiService/EShop.ApiService.http` for all five product operations. Development-only OpenAPI is available from the API, and Aspire health endpoints are `/health` and `/alive`.

## Implementation conventions

- Keep API routing in static endpoint extension classes under `src/EShop.ApiService/Endpoints`; keep state and CRUD behavior in services under `Services`.
- Group related Minimal API routes with `MapGroup` (for example, `/api/products`) and keep route registration in the endpoint extension class rather than placing it directly in `Program.cs`.
- Register application services in the relevant `Program.cs`. `ProductService` must remain a singleton while it owns the in-memory product list.
- Product routes use the `/api/products` group and return `200` for successful reads/updates, `201` with a `Location` header for creation, `204` for successful deletion, and `404` when an ID is missing.
- The `Product` model is a mutable DTO with non-null string defaults and a decimal `Price`. New product requests do not supply the server-generated `Id`; updates preserve the route ID.
- Preserve the service's clone-and-lock behavior when changing product storage or CRUD methods. Do not expose `_products` or its mutable elements directly.
- Call `AddServiceDefaults()` during host setup and `MapDefaultEndpoints()` after building both executable services so service discovery, resilience, telemetry, and health behavior remain consistent.
- Keep OpenAPI mapping development-only as it is currently configured in `EShop.ApiService/Program.cs`.
- The frontend is a Blazor Web App with interactive server components. Add pages under `src/EShop.Web/Components/Pages`, use the shared layout/navigation components, and register any required services in `EShop.Web/Program.cs`.
- Aspire resource names and references are defined in `src/EShop.AppHost/AppHost.cs`; update those references when adding services so service discovery and startup ordering remain correct.

## .NET 10 and C# style

- Target `net10.0` and preserve the existing nullable-reference-types and implicit-global-usings settings in each project.
- Follow the repository's modern C# style: file-scoped namespaces, top-level statements, collection expressions (`[...]`), target-typed `new()`, and expression-bodied members where they improve readability.
- Prefer ASP.NET Core Minimal API patterns already used here: dependency injection in route-handler parameters, typed route constraints such as `/{id:int}`, explicit `Results` responses, and development-only OpenAPI registration.
- Keep application startup wiring in `Program.cs`, endpoint mapping in dedicated static extension classes, and domain state/behavior in services. Avoid moving business logic into route handlers.
