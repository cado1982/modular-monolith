# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build / Run

- Solution file is the new XML format: `ModularMonolith.slnx` (no `.sln`).
- `dotnet build ModularMonolith.slnx` — build everything.
- `dotnet run --project src/Aspire/ModularMonolith.AppHost` — run via the Aspire AppHost (brings up the Aspire dashboard and orchestrates the Api). This is the normal F5 entry point.
- `dotnet run --project src/Api/ModularMonolith.Host` — run the host directly without the AppHost (no dashboard, no orchestrated resources).
- No test projects exist yet; there is no lint/format script beyond what the analyzers enforce at build time.
- SDK is pinned in `global.json` (currently `10.0.103`, `rollForward: latestFeature`). Target framework, `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors=true`, and `AnalysisLevel=latest-recommended` are all set globally in `Directory.Build.props`, so any warning breaks the build.
- Central Package Management is enabled via `Directory.Packages.props` with `CentralPackageTransitivePinningEnabled=true`. Add package versions there (`<PackageVersion .../>`), and reference them from csproj files with `<PackageReference Include="..." />` (no `Version` attribute).

## Architecture

Clean-architecture modular monolith. Each module under `src/Modules/<Module>/` is a vertical slice of four projects, and all modules are composed into one ASP.NET Core host at `src/Api/ModularMonolith.Host`. The Api is orchestrated at dev time by a .NET Aspire AppHost under `src/Aspire/`.

Per-module project layout and the **only allowed** reference direction:

```
Domain            (no refs)
  ← Application   (refs Domain)
      ← Infrastructure  (refs Application; persistence, external adapters)
      ← Api             (refs Application + FrameworkReference Microsoft.AspNetCore.App; endpoints/controllers)
```

Notes that are easy to miss:
- `Api` depends on `Application`, not on `Domain` directly. Don't add a Domain project reference to Api — go through Application.
- Only `Api` pulls in `Microsoft.AspNetCore.App`; `Domain` / `Application` / `Infrastructure` stay framework-free.
- `ModularMonolith.Host.csproj` references each module's `Infrastructure` and `Api` only. Domain/Application are pulled in transitively. New modules must follow the same two-reference composition.
- Existing modules: `Integration`, `Quality`. Each currently contains only an empty `AssemblyMarker` static class used as an assembly anchor (e.g. for `typeof(AssemblyMarker).Assembly` in DI/MediatR/AutoMapper scanning). Keep it when adding code.
- Cross-module calls should go through a module's `Application` (or a published contracts surface) — never reach into another module's `Domain` or `Infrastructure`.
- `Program.cs` is a minimal top-level-statements host; module wire-up (DI, endpoint mapping) is expected to be added via extension methods in each module's `Infrastructure` and `Presentation` and called from `Program.cs`. It already calls `builder.AddServiceDefaults()` and `app.MapDefaultEndpoints()` — leave those in place when wiring modules.

### Aspire layer (`src/Aspire/`)

- `ModularMonolith.AppHost` — distributed-application orchestrator. Uses the `Aspire.AppHost.Sdk`. Add resources (databases, caches, queues) and register services via `builder.AddProject<Projects.*>(...)` / `builder.AddContainer(...)` in `AppHost.cs`. The Api is already registered as `"api"`.
- `ModularMonolith.ServiceDefaults` — shared extensions applied by every hosted service. Provides OpenTelemetry (logs/metrics/traces), standard HTTP resilience, service discovery, and `/health` + `/alive` endpoints (dev-only by default). Any new hosted project in this solution should `ProjectReference` ServiceDefaults and call `builder.AddServiceDefaults()` + `app.MapDefaultEndpoints()` before `Build()`/`Run()`. Do not put module-specific wiring here.
- Module projects (`Domain` / `Application` / `Infrastructure` / `Presentation`) should **not** reference Aspire or ServiceDefaults — those are host concerns. Keep the dependency at the composition root (Api / AppHost).

## Conventions

- Project names follow `ModularMonolith.<Module>.<Layer>`; namespaces mirror that exactly.
- Folder layout per module follows the same four-project split — don't collapse layers into one project.
- Because warnings are errors, fix nullable/analyzer diagnostics inline; do not suppress project-wide.
