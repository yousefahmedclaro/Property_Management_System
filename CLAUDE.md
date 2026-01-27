# Claro CRM - Project Guide

## Overview

Claro CRM is a .NET 10 modular monolith backend solution built with Clean Architecture principles. It manages assets, studies, projects, companies, and user identity with support for localization, notifications, and AI services.

## Tech Stack

- **.NET 10** - Target framework
- **ASP.NET Core** - Web API
- **Entity Framework Core 9** - ORM/Data access
- **MediatR** - CQRS pattern implementation
- **FluentValidation** - Request validation
- **Serilog** - Logging
- **Swashbuckle** - OpenAPI/Swagger documentation

## Project Structure

```
ClaroCRM.sln
├── ClaroWeb/API/              # Main API entry point
├── Domain/                    # Shared domain primitives
├── Application/               # Shared application layer
├── Infrastructure/            # Shared infrastructure (ClaroDbContext)
├── Contracts/                 # Cross-module communication contracts
│   ├── Base.Contract/
│   ├── Identity.Contract/
│   ├── AssetsCrm.Contract/
│   └── Notifications.Contract/
├── Modules/
│   ├── Identity/              # User authentication & authorization
│   │   ├── Identity.Api/
│   │   ├── Identity.Application/
│   │   ├── Identity.Domain/
│   │   └── Identity.Infrastructure/
│   ├── AssetsCrm/             # Core assets management
│   │   ├── AssetsCrm.Api/
│   │   ├── AssetsCrm.Application/
│   │   ├── AssetsCrm.Domain/
│   │   └── AssetsCrm.Infrastructure/
│   └── Notifications/         # Notification system
│       ├── Notifications.Api/
│       ├── Notifications.Application/
│       ├── Notifications.Domain/
│       └── Notifications.Infrastructure/
├── Common/
│   ├── Common.Api/            # Shared API base controllers
│   ├── EmailService/          # Email integration
│   ├── SmsService/            # SMS integration
│   └── Services/AiService/    # AI service integration
└── Message broker/            # Message broker infrastructure
```

## Architecture Patterns

### Clean Architecture Layers (per module)

1. **Domain** - Entities, value objects, domain events, interfaces
2. **Application** - Commands, Queries, Validators, Handlers (CQRS via MediatR)
3. **Infrastructure** - DbContext, repositories, external service implementations
4. **Api** - Controllers, route configuration

### CQRS Pattern

Commands and Queries are in the Application layer with nested validators and handlers:

```csharp
// Command structure
public class AssetsPostCommand : IRequest<string>
{
    // Properties...

    public class Validator : AbstractValidator<AssetsPostCommand> { }

    public class Handler : IRequestHandler<AssetsPostCommand, string>
    {
        public async Task<string> Handle(AssetsPostCommand request, CancellationToken ct)
        {
            // Implementation
        }
    }
}
```

### Naming Conventions

- **Commands**: `{Entity}{Action}Command.cs` (e.g., `AssetsPostCommand`, `AssetsPutCommand`, `AssetsDeleteCommand`)
- **Queries**: `{Entity}Get{Type}Query.cs` (e.g., `AssetsGetPageQuery`, `AssetsGetQuery`, `AssetGetLookUpListQuery`)
- **Controllers**: `{Entity}Controller.cs`
- **DbContext Interface**: `I{Module}DbContext.cs`
- **DbContext Implementation**: `{Module}DbContext.cs`

### Entity Base Classes

Entities inherit from `AuditableEntity<TId>` and implement `IHasDomainEvent` for domain events.

### Localization

Use `LocalizedString` value object for multi-language text fields:
```csharp
public LocalizedString Name { get; set; }
// Convert with: request.Name.ToLocalizedString()
```

## Key Modules

### AssetsCrm Module
Core business module managing:
- **Assets** - Main entities with location, project, company associations
- **Studies** - Asset studies/valuations with values
- **Companies** - Company management
- **Locations** - Asset locations
- **Projects** - Asset projects
- **OrderAssets** - Asset orders
- **Values** - Study values/measurements
- **Comments** - Asset comments with resolution tracking
- **Tags** - Asset tagging system

### Identity Module
- User management (CRUD)
- Authentication (Login, JWT tokens, refresh tokens)
- Session management
- Role-based authorization

### Notifications Module
- Notification management
- Push notification support

## Build & Run

```bash
# Build solution
dotnet build ClaroCRM.sln

# Run API
dotnet run --project ClaroWeb/API/API.csproj

# Run with watch
dotnet watch run --project ClaroWeb/API/API.csproj
```

## Database Migrations

Each module has its own DbContext and migrations:

```bash
# AssetsCrm migrations
dotnet ef migrations add <MigrationName> --project Modules/AssetsCrm/AssetsCrm.Infrastructure --startup-project ClaroWeb/API

# Identity migrations
dotnet ef migrations add <MigrationName> --project Modules/Identity/Identity.Infrastructure --startup-project ClaroWeb/API

# Notifications migrations
dotnet ef migrations add <MigrationName> --project Modules/Notifications/Notifications.Infrastructure --startup-project ClaroWeb/API

# Apply migrations
dotnet ef database update --project <Infrastructure Project> --startup-project ClaroWeb/API
```

## API Conventions

### Controller Base Classes
- `ApiControllerBaseAdminPanel` - Admin panel endpoints
- `ApiControllerBaseUserPortal` - User portal endpoints
- `ApiControllerBase` - Legacy/general endpoints

### Authorization
- `[Authorize]` - Requires authentication
- `[RoleAuthorize(Role.Admin)]` - Admin-only endpoints

### Response Types
- Paginated results: `PaginatedList<TDto>`
- Lookup lists: `List<TLookupVM>`
- Create operations return: `HttpResult<string>` (ID of created entity)

## Common Patterns

### Adding a New Entity

1. Create entity in `{Module}.Domain/Entities/`
2. Add DbSet to `I{Module}DbContext` and `{Module}DbContext`
3. Create Commands in `{Module}.Application/Commands/{Entity}/`
4. Create Queries in `{Module}.Application/Queries/{Entity}/`
5. Create Controller in `{Module}.Api/Controllers/`
6. Add EF configuration if needed
7. Create and apply migration

### Adding a New Command

```csharp
public class EntityPostCommand : IRequest<string>
{
    // Properties from request body

    public class Validator : AbstractValidator<EntityPostCommand>
    {
        public Validator(IDbContext context)
        {
            // Validation rules
        }
    }

    public class Handler(IDbContext context) : IRequestHandler<EntityPostCommand, string>
    {
        public async Task<string> Handle(EntityPostCommand request, CancellationToken ct)
        {
            var entity = new Entity { /* map properties */ };
            await context.Entities.AddAsync(entity, ct);
            await context.SaveChangesAsync(ct);
            return entity.Id.ToString();
        }
    }
}
```

## Configuration

- Main configuration in `ClaroWeb/API/appsettings.json`
- Connection strings configured per environment
- Logging configured via Serilog

## Branch Strategy

- `main` - Production branch
- `Studies-Module` - Feature branch for Studies functionality
