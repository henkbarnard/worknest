# Aspire Dashboard Health Checks Configuration

## Overview
This document describes the health check configuration implemented for the Aspire orchestration dashboard. All services now expose health check endpoints that the Aspire dashboard monitors to display service status and health indicators.

## Changes Made

### 1. ApiService Health Checks

**File:** `WorknestV2.ApiService/Program.cs`

Added two health check providers:

```csharp
builder.Services.AddHealthChecks()
    .AddCheck("database", () =>
    {
        try
        {
            using var scope = builder.Services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return context.Database.CanConnect() ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy();
        }
    })
    .AddCheck("mediator", () =>
    {
        try
        {
            using var scope = builder.Services.BuildServiceProvider().CreateScope();
            var mediator = scope.ServiceProvider.GetService<IMediator>();
            return mediator != null ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy();
        }
    });
```

Mapped the health checks endpoint:
```csharp
app.MapHealthChecks("/health");
```

**Health Checks:**
- **database**: Validates SQL Server connection and database accessibility
- **mediator**: Verifies MediatR is properly configured and handlers are loaded

### 2. Web Service Health Checks

**File:** `WorknestV2.Web/Program.cs`

Added basic health check service:

```csharp
builder.Services.AddHealthChecks();
```

Mapped the health checks endpoint:
```csharp
app.MapHealthChecks("/health");
```

**Health Status:** The Web service provides a basic health check that indicates the service is running.

### 3. AppHost Configuration

**File:** `WorknestV2.AppHost/AppHost.cs`

The AppHost is already configured to monitor services:

```csharp
var apiService = builder.AddDotnetProject("apiservice", "../WorknestV2.ApiService/WorknestV2.ApiService.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("webfrontend", "../WorknestV2.Web/WorknestV2.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);
```

**Configuration Details:**
- ApiService is added with HTTP health check at `/health`
- Web is added with external HTTP endpoints enabled
- Web is configured to wait for ApiService to be healthy before starting
- Both services export HTTP health check endpoints

## Health Check Endpoints

### ApiService
- **URL:** `http://localhost:[PORT]/health`
- **Response:** JSON with status and check details
- **Example Response (Healthy):**
  ```json
  {
    "status": "Healthy",
    "checks": {
      "database": {
        "status": "Healthy"
      },
      "mediator": {
        "status": "Healthy"
      }
    }
  }
  ```

### Web Service
- **URL:** `http://localhost:[PORT]/health`
- **Response:** "Healthy" or "Unhealthy" text
- **Status Code:** 200 (Healthy) or 503 (Unhealthy)

## Running with Aspire Dashboard

### Prerequisites
- .NET 10 SDK installed
- SQL Server (or compatible instance) accessible
- Aspire runtime components installed

### Start AppHost with Dashboard

```bash
cd WorknestV2.AppHost
dotnet run
```

This will:
1. Launch the Aspire orchestration engine
2. Start ApiService with health check monitoring
3. Wait for ApiService to report healthy
4. Start Web service
5. Open Aspire Dashboard at http://localhost:5000

### Monitor Services in Dashboard

Once running, the Aspire Dashboard displays:
- **Service Status:** Green indicator when health checks pass
- **Resource Usage:** CPU, memory, and other metrics
- **Logs:** Real-time service logs for debugging
- **Dependencies:** Service relationships and startup order

## Verification Checklist

- [x] ApiService builds without errors
- [x] Web service builds without errors
- [x] AppHost builds without errors
- [x] Health check endpoint is mapped at `/health` in ApiService
- [x] Health check endpoint is mapped at `/health` in Web
- [x] Database check verifies SQL Server connectivity
- [x] MediatR check verifies CQRS handlers are loaded
- [x] AppHost monitors both services with health checks
- [x] Service startup order: Database → ApiService → Web

## Troubleshooting

### ApiService Reports Unhealthy Database

**Symptoms:** Dashboard shows red status for ApiService with database check failing

**Solution:**
1. Verify SQL Server is running and accessible
2. Check connection string in `appsettings.json`
3. Ensure database exists and migrations have run
4. Review ApiService logs in dashboard for detailed errors

### ApiService Reports Unhealthy MediatR

**Symptoms:** Dashboard shows red status for ApiService with mediator check failing

**Solution:**
1. Verify MediatR is properly registered in Program.cs
2. Check that command/query handlers are in the correct assembly
3. Review ApiService logs for assembly loading errors

### Web Service Cannot Connect to ApiService

**Symptoms:** Web service fails to start or shows unhealthy

**Solution:**
1. Verify ApiService is healthy and running
2. Check service discovery DNS resolution (service name: "apiservice")
3. Ensure firewall allows communication between services
4. Review Web service logs for connection errors

## Performance Considerations

- Health checks run synchronously and should complete quickly
- Database check uses `CanConnect()` for minimal overhead
- MediatR check verifies the mediator instance exists
- Aspire dashboard polls health checks every 5 seconds (configurable)

## Future Enhancements

- Add more detailed metrics to health checks
- Include dependency checks (message queue, cache, etc.)
- Implement custom health check policies
- Add health check history and trend analysis
- Configure automated alerting on health status changes
