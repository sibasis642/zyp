# Progress Tracker

This should be maintained by the agent.

## Current Phase

Background analytics consumer complete (spec: `context/specs/09-background-analytics-update.md`)

## Completed Tasks

### Spec 01 — Project Template
- [x] Created `Zyp.Domain`, `Zyp.Application`, `Zyp.Infrastructure`, `Zyp.Api`
- [x] Wired Clean Architecture project references
- [x] Added all projects to `Zyp.sln`

### Spec 02 — Create URL Shortener
- [x] Added `Url` domain entity (`Id`, `ShortUrl`, `LongUrl`, `CreatedAt`, `ExpiresAt`, `ClickCount`)
- [x] Implemented `UrlShorteningService` with collision retry (5 attempts) and duplicate long URL handling
- [x] Implemented `IUrlRepository` with EF Core (`ZypDbContext`, `UrlRepository`)
- [x] Implemented base62 short code generator (7 chars)
- [x] Added API endpoints:
  - `POST /api/urls` — create short URL
  - `GET /{shortCode}` — 302 redirect to long URL
  - `GET /api/urls/{shortCode}/analytics` — click analytics
- [x] Added input validation (`UrlValidator`, API model validation)
- [x] Added Swagger UI (Development environment)
- [x] Added `Zyp.Tests` with unit and integration tests

### Spec 03 — Redirect Controller Fix
- [x] Added explicit `GET /favicon.ico` handler returning 404 (ignored by redirect flow)
- [x] Added early short-code validation in redirect controller to ignore invalid browser requests without calling the service
- [x] Added integration tests verifying favicon is ignored and does not increment click count

### Spec 04 — Add Caching Layer
- [x] Added `IRedirectCache` abstraction in Application layer
- [x] Implemented `RedisRedirectCache` (Redis via `IDistributedCache`) in Infrastructure
- [x] Implemented `InMemoryRedirectCache` for test environment
- [x] Applied cache-aside pattern in `GetRedirectUrlAsync` for redirect flow
- [x] Warm cache on URL creation (new and duplicate long URLs)
- [x] Added Redis connection string to `appsettings.json`
- [x] Added unit and integration tests for caching behavior

### Spec 05 — Click Updates
- [x] Replaced read-modify-write click increment with atomic DB `ExecuteUpdateAsync` for SQL Server
- [x] Added synchronized increment fallback for non-relational providers (tests)
- [x] Added unit test for 100 concurrent increments without lost updates
- [x] Added integration test for 50 concurrent redirects with correct click count

### Spec 06 — Key Vault Integration
- [x] Added `ISecretManager` abstraction in Application layer
- [x] Implemented `AzureKeyVaultSecretManager` and `ConfigurationSecretManager` in Infrastructure
- [x] Added `AddZypKeyVault` configuration extension for Azure Key Vault
- [x] Registered secret management via `AddSecretManagement` DI extension
- [x] Removed plaintext secrets from `appsettings.json`; secrets loaded from Key Vault in non-dev environments
- [x] Added `appsettings.Development.json` and User Secrets support for local development
- [x] Added unit tests for secret configuration and configuration-based secret manager

### Spec 07 — App Logging
- [x] Added `IApplicationInsightsConfigurator` abstraction in Application layer
- [x] Implemented `ApplicationInsightsConfigurator` and `AddZypLogging` in Infrastructure
- [x] Wired Azure Application Insights telemetry for non-Development environments
- [x] Application Insights connection string sourced from configuration (Key Vault via secret manager)
- [x] `ILogger` output forwarded to Application Insights in enabled environments

### Spec 08 — Async Analytics
- [x] Added `IClickAnalyticsPublisher` abstraction and `ClickAnalyticsEvent` model
- [x] Implemented `AzureServiceBusClickAnalyticsPublisher` for production
- [x] Implemented `InMemoryClickAnalyticsPublisher` for Testing/Development
- [x] Redirect flow publishes click analytics asynchronously (no synchronous DB increment)
- [x] Background queue consumer left out of scope per spec
- [x] Added unit and integration tests for async analytics capture

### Spec 09 — Background Analytics Update
- [x] Added `IClickAnalyticsProcessor` in Application layer with batch consolidation by short code
- [x] Added `IncrementClickCountsAsync` batch update on `IUrlRepository` / `UrlRepository`
- [x] Created `Zyp.Functions` Azure Function with batched Service Bus queue trigger (`IsBatched = true`)
- [x] Function delegates to Application layer; Infrastructure performs consolidated DB updates
- [x] Added `AddInfrastructureForAnalyticsConsumer` DI extension for the function host
- [x] Added unit tests for processor consolidation and batch repository increments
- [x] Added integration tests verifying click counts update after batch processing

## Architectural Decisions

- Clean Architecture layering:
  - `Zyp.Api` → `Zyp.Application`, `Zyp.Infrastructure`
  - `Zyp.Infrastructure` → `Zyp.Application`, `Zyp.Domain`
  - `Zyp.Application` → `Zyp.Domain`
- Target framework: `net10.0`
- Short codes: 7-char base62, collision retry up to 5 times
- Duplicate long URLs return existing short code
- Click count incremented atomically on redirect via `ExecuteUpdateAsync` (SQL Server) — retained on repository for downstream consumer
- Redirect analytics captured asynchronously via Azure Service Bus queue (`click-analytics`); background `Zyp.Functions` consumer batches messages and applies consolidated DB updates
- Redis cache-aside for redirect lookups (`zyp:redirect:{shortCode}`, 24h TTL)
- Swashbuckle.AspNetCore 10.2.3 for .NET 10 Swagger compatibility
- Secrets managed via loosely coupled `ISecretManager`; Azure Key Vault used when `KeyVault:Uri` is configured
- Key Vault secrets map to configuration keys (e.g. `ConnectionStrings--DefaultConnection`)
- Application Insights enabled for Staging/Production when `ApplicationInsights:ConnectionString` is set; disabled in Development and Testing

## Session Notes

- Resumed from partial implementation after token exhaustion.
- Fixed `Program` partial class build error for integration testing.
- Fixed Swashbuckle 7.x incompatibility with .NET 10 (upgraded to 10.2.3).
- Fixed test DB isolation via `TestDatabaseName` configuration.
- Fixed `IncrementClickCountAsync` — EF InMemory does not support `ExecuteUpdateAsync`.
- Applied EF Core `InitialCreate` migration to Azure SQL database.
- Implemented spec 09: `Zyp.Functions` Service Bus batch trigger processes click events via `IClickAnalyticsProcessor`; consolidated increments per short code through `IncrementClickCountsAsync`.
