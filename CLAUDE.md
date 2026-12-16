# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Fast Clock App 3 - A Blazor WebAssembly application for model railway module meetings, providing a synchronized fast clock system with digital and analogue displays. Supports 15 European languages.

**Live instance**: https://fastclock.azurewebsites.net/

## Build Commands

```bash
# Build the entire solution
dotnet build "Module Meeting App.slnx"

# Build specific project
dotnet build src/Server/App.Server.csproj

# Run the server (hosts both API and Blazor client)
dotnet run --project src/Server/App.Server.csproj

# Run all tests (Microsoft.Testing.Platform, set in global.json)
dotnet test --solution "Module Meeting App.slnx"

# Run a specific test
dotnet test --project src/Clock.Tests/Clock.Tests.csproj --filter "FullyQualifiedName~TestMethodName"

# Publish a self-contained single-file server zip (RIDs: win-x64, win-arm64, linux-arm, linux-arm64, osx-x64)
dotnet publish src/Server/App.Server.csproj -c Release -r win-x64

# The Linux zips are built for .NET 10 (the 3.9–4.1.1 .NET 11 server did not work on a Raspberry Pi where 3.8.1 did).
# Needs the wasm-tools-net10 workload; restore explicitly, else the client may use .NET 11 assets
dotnet restore src/Server/App.Server.csproj -r linux-arm64 -p:AppTargetFramework=net10.0
dotnet publish src/Server/App.Server.csproj -c Release -r linux-arm64 --no-restore -p:AppTargetFramework=net10.0
```

`AppTargetFramework=net10.0` (Directory.Build.props) also switches the framework packages to `FrameworkPackageVersion` 10.0.x. Code must compile on .NET 10 too: CI builds the server for it. C# 15 closed records and unions get their compiler types from `src/Contract/CompilerServicesPolyfills.cs` there; use `#if NET11_0_OR_GREATER` for .NET 11-only APIs.

## Publishing

`.github/workflows/publish.yml` builds and tests every pull request and push to `master`. A push to `master` releases the `<Version>` in `Directory.Build.props` when it is not released yet; never push tags by hand. To release, step up `<Version>`, add its section to `RELEASENOTES.md`, and merge to `master`:
- **NuGet** `Tellurian.Trains.MeetingApp.Contracts` via nuget.org trusted publishing (user `tellurian`). The policy is bound to the file name `publish.yml`; do not rename it.
- **Azure** web app `fastclock` (framework dependent) via OpenID Connect, using the GitHub environment `production` and its variables `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`.
- **GitHub release** with self-contained single-file server zips per platform and `fastclock-openapi.json`. The workflow creates the tag `v<Version>` and the release after a successful Azure deployment; the release notes are the version's section of `RELEASENOTES.md`.
- The NuGet package is published when its version is not on nuget.org; the app is released when the tag `v<Version>` does not exist.

NuGet and Azure can also be run manually (workflow_dispatch).

## Architecture

### Solution Structure

```
src/
├── Server/      # ASP.NET Core Web API + Blazor WebAssembly host
├── Client/      # Blazor WebAssembly frontend (SPA)
├── Clock/       # Core business logic library (clock state, timing)
├── Contract/    # Shared API data contracts (published to NuGet)
├── Clock.Tests/  # MSTest unit tests of Clock and Contract
├── Client.Tests/ # MSTest unit tests of the client's display logic and services
└── Server.Tests/ # MSTest end-to-end tests of the HTTP API and event stream (WebApplicationFactory)
```

### Key Architectural Patterns

**Server hosts Client**: The Server project references Client and serves it as a hosted Blazor WebAssembly app. Run only the Server project for development.

**Contract package**: `Tellurian.Trains.MeetingApp.Contracts` is published to NuGet for external API consumers. Contains DTOs (`ClockStatus`, `ClockSettings`, `ClockUser`) and service interfaces (`IClockService`, `IClockAdministratorService`).

**Clock management**: `ClockServers` (singleton) manages multiple named `ClockServer` instances. Each clock operates independently with its own settings, users, and state.

### API Routes

Base: `/api/clocks`

- `GET /{clock}/events` - Server Sent Events with time and status (used by the built-in client; see `src/Contract/SSE.txt`)
- `GET /{clock}/Time` - Get clock status (polling, kept for older clients)
- `PUT /{clock}/start` - Start clock (requires user registration)
- `PUT /{clock}/stop/{reason}` - Stop clock with reason
- `PUT /{clock}/user` - Register/update user
- `GET/PUT /{clock}/settings` - Admin settings (requires password)
- `POST /create` - Create new clock instance

### Key Interfaces

- `IClock` (Clock/): Core clock behavior - time, state, users
- `TimeProvider` (.NET): all clock time comes from it. `ClockServer` advances fast time every 100 ms by the measured real time × speed, so fast minutes are precise and do not drift
- `IClockService`, `IClockAdministratorService` (Contract/): Client service contracts
- `ClockEventsFollower` (Contract/Events/): reads the event stream and reconnects with growing waits (`ReconnectDelay`); the client's clock page uses it
- Days: a clock counts weekdays or session numbers (`DayMode`, start session 1–14). A game time has either a session number or a weekday, never both

## Code Style

Enforced via `.editorconfig`:
- File-scoped namespaces
- Expression-bodied members when single-line
- Tabs = 4 spaces, LF line endings (`.gitattributes`)
- Interfaces prefixed with `I`
- PascalCase for types, properties, methods

Global settings in `Directory.Build.props`:
- Nullable reference types enabled
- Latest C# language version
- .NET analyzers enabled

## Localization

15 languages supported via `.resx` files in:
- `src/Client/Resources/` - UI strings
- `src/Contract/Resources/` - Shared strings

Add translations by creating/editing `App.{culture}.resx` files. Supported cultures: cs, da, de, fi, fr, hu, it, nb, nl, nn, pl, sk, sv.

## Testing

MSTest (`MSTest.Sdk`, Microsoft.Testing.Platform) with method-level parallel execution, set in `Clock.Tests/_AssemblySettings.cs`. Test helpers in `Clock.Tests/Helpers/`:
- `TestTimeProvider` - a `TimeProvider` whose time the test sets; its timers never fire, so tests call `ClockServer.OnTimer()` or `Tick()` (one real second)

Tests cover clock server functionality, JSON serialization, and settings management.

## Code Review

Reviews and the definition of done follow the user-level `tellurian-review` skill, the strict baseline common to all Tellurian.Trains repos. Rules in this file add to it; where they contradict it, raise the conflict.
