# Zyp

Zyp is a URL shortener built with Clean Architecture on .NET 10. Users submit a long URL and receive a fixed-length short code; requests to the short URL are redirected, and click analytics are captured asynchronously.

## Features

- Create short URLs (7-character base62 codes)
- Redirect short URLs to the original long URL (302)
- Return existing short code for duplicate long URLs
- Redis cache-aside for redirect lookups
- Async click analytics via Azure Service Bus
- Background batch processing of analytics updates (Azure Function)
- Azure Key Vault integration for secrets (non-Development environments)
- Application Insights logging (Staging/Production)

## Solution Structure

```
Zyp.sln
src/
  Zyp.Domain/           Domain entities
  Zyp.Application/      Use cases, interfaces, validation
  Zyp.Infrastructure/ EF Core, Redis, Service Bus, Key Vault, App Insights
  Zyp.Api/              Web API (presentation)
  Zyp.Functions/        Azure Function consumer (presentation)
tests/
  Zyp.Tests/            NUnit unit and integration tests
context/
  specs/                Feature specifications
  progress-tracker.md   Implementation progress
```

### Layering

- `Zyp.Api` / `Zyp.Functions` → `Zyp.Application`, `Zyp.Infrastructure`
- `Zyp.Infrastructure` → `Zyp.Application`, `Zyp.Domain`
- `Zyp.Application` → `Zyp.Domain`

## Tech Stack

| Area | Technology |
|------|------------|
| Runtime | .NET 10 |
| API | ASP.NET Core Web API |
| Functions | Azure Functions (isolated worker, v4) |
| Database | SQL Server (EF Core) |
| Cache | Redis |
| Messaging | Azure Service Bus |
| Secrets | Azure Key Vault |
| Telemetry | Application Insights |
| Tests | NUnit |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or Azure SQL)
- Redis (local or hosted)
- Azure Service Bus namespace and `click-analytics` queue (for full analytics flow)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local) (for local Functions)

Install Functions Core Tools on macOS:

```bash
brew tap azure/functions
brew install azure-functions-core-tools@4
```

## Configuration

### API (`src/Zyp.Api`)

Use `appsettings.Development.json`, environment variables, or User Secrets (`zyp-api-dev-secrets`).

| Setting | Description |
|---------|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `ConnectionStrings:Redis` | Redis connection string |
| `ConnectionStrings:ServiceBus` | Service Bus connection string |
| `ServiceBus:ClickAnalyticsQueueName` | Queue name (default: `click-analytics`) |
| `KeyVault:Uri` | Key Vault URI (loaded when set and not in Testing) |
| `ApplicationInsights:ConnectionString` | App Insights connection string |

### Functions (`src/Zyp.Functions`)

Configure `local.settings.json`:

| Setting | Description |
|---------|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `ConnectionStrings:ServiceBus` | Service Bus connection string |
| `ServiceBus:ClickAnalyticsQueueName` | Queue name (default: `click-analytics`) |
| `AzureWebJobsStorage` | Storage account for Functions host |

### Key Vault secret mapping

When `KeyVault:Uri` is configured, secrets are loaded using environment-specific credentials (not `DefaultAzureCredential`):

| Environment | Credential |
|-------------|------------|
| Development | `ClientSecretCredential` when `KeyVault:TenantId`, `KeyVault:ClientId`, and `KeyVault:ClientSecret` are set; otherwise `AzureCliCredential` (`az login`) |
| Production / Staging | `ManagedIdentityCredential` (system-assigned, or user-assigned when `KeyVault:ManagedIdentityClientId` is set) |

Ensure the App Service or Function App has a managed identity enabled and Key Vault access policies / RBAC (`Key Vault Secrets User`) assigned.

Secret names use `--` instead of `:` and are mapped automatically by the Key Vault configuration provider:

| Key Vault secret | Configuration key |
|------------------|-------------------|
| `ConnectionStrings--DefaultConnection` | `ConnectionStrings:DefaultConnection` |
| `ConnectionStrings--Redis` | `ConnectionStrings:Redis` |
| `ConnectionStrings--ServiceBus` | `ConnectionStrings:ServiceBus` |
| `ApplicationInsights--ConnectionString` | `ApplicationInsights:ConnectionString` |

## Getting Started

### 1. Restore and build

```bash
dotnet restore Zyp.sln
dotnet build Zyp.sln
```

### 2. Apply database migrations

```bash
dotnet ef database update \
  --project src/Zyp.Infrastructure/Zyp.Infrastructure.csproj \
  --startup-project src/Zyp.Api/Zyp.Api.csproj
```

### 3. Run the API

```bash
dotnet run --project src/Zyp.Api/Zyp.Api.csproj
```

Swagger UI is available in Development at `/swagger`.

### 4. Run the analytics consumer (optional)

```bash
cd src/Zyp.Functions
func start
```

The Functions host registers only analytics consumer dependencies (`IClickAnalyticsProcessor` + `IUrlRepository`), not the full API service graph.

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/urls` | Create a short URL |
| `GET` | `/{shortCode}` | Redirect to the long URL (302) |
| `GET` | `/api/urls/{shortCode}/analytics` | Get click count for a short URL |

### Example

```bash
# Create short URL
curl -X POST http://localhost:5000/api/urls \
  -H "Content-Type: application/json" \
  -d '{"longUrl":"https://example.com/my-long-page"}'

# Redirect (no auto-follow)
curl -i http://localhost:5000/abc1234

# Analytics
curl http://localhost:5000/api/urls/abc1234/analytics
```

## Analytics Flow

```
Redirect request
  → cache-aside lookup (Redis)
  → publish ClickAnalyticsEvent to Service Bus
  → 302 response (no synchronous DB write)

Azure Function (batched Service Bus trigger)
  → deserialize messages
  → consolidate by short code
  → IncrementClickCountsAsync (atomic DB update per code)
```

## Tests

```bash
dotnet test Zyp.sln
```

The test suite includes unit tests (services, repository, caching, secrets, analytics) and integration tests (API endpoints, async analytics, batch processing).

## Design Notes

- Short codes are 7-character base62 strings with up to 5 collision retries.
- Duplicate long URLs return the existing short code.
- Redirect analytics are published asynchronously; click counts are updated by the background consumer.
- `ExpiresAt` exists on the `Url` entity for future use; expiration is not enforced yet.
- Authentication is out of scope.

## Further Reading

- `context/project-overview.md` — product goals and assumptions
- `context/progress-tracker.md` — implementation status by spec
- `context/specs/` — feature specifications
- `docs/ArchitectureDecisions.md` — architecture notes
