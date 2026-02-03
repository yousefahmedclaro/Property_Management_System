# Claro CRM Backend

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Version](https://img.shields.io/badge/Version-Beta-red)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-blue)
![Pattern](https://img.shields.io/badge/Pattern-Modular%20Monolith-green)

Claro CRM is a modular monolith backend solution built with .NET 10 and Clean Architecture principles. It provides property management, contracts/owners/buyers, identity management, and notification services.

## Technologies

| Category | Technology |
|----------|------------|
| Framework | .NET 10, ASP.NET Core 9 |
| ORM | Entity Framework Core 9 |
| CQRS | MediatR |
| Validation | FluentValidation |
| API Docs | Swashbuckle (Swagger/OpenAPI) |
| Logging | Serilog |
| Storage | AWS S3, Local Storage |
| Messaging | Email Service, SMS Service |

## Project Structure

```
ClaroCRM.sln
├── ClaroWeb/API/                 # Main API entry point
├── Domain/                       # Shared domain primitives
├── Application/                  # Shared application layer
├── Infrastructure/               # Shared infrastructure
├── Contracts/                    # Cross-module contracts
│   ├── Base.Contract/
│   ├── Identity.Contract/
│   ├── AssetsCrm.Contract/
│   └── Notifications.Contract/
├── Modules/
│   ├── Identity/                 # Authentication & Authorization
│   ├── AssetsCrm/                # Core asset management
│   └── Notifications/            # Notification system
└── Common/
    ├── Common.Api/               # Shared API components
    ├── EmailService/             # Email integration
    ├── SmsService/               # SMS integration
    └── Services/AiService/       # AI service integration
```

## Modules

### Property
Core business module for managing:
- Properities with geolocation support
- Owners and Renters
- Contracts and projects
- Parent and Child Locations
- Categories and tags

### Identity
- User authentication (JWT)
- Role-based authorization
- Session management
- Token refresh

### Notifications
- Push notifications
- Notification management

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (or configure for your preferred database)

### Build & Run

```bash
# Clone the repository
git clone https://github.com/ClaroEg-Solutions/Claro-CRM.git
cd Claro-CRM

# Restore dependencies
dotnet restore

# Build the solution
dotnet build ClaroCRM.sln

# Run the API
dotnet run --project ClaroWeb/API/API.csproj

# Or with hot reload
dotnet watch run --project ClaroWeb/API/API.csproj
```

The API will be available at `https://localhost:5001` (or the configured port).

### Database Configuration

1. Update the connection string in `ClaroWeb/API/appsettings.json`
2. The database will be created automatically on first run

### Database Migrations

Each module has its own DbContext. Run migrations per module:

```bash
# AssetsCrm Module
dotnet ef migrations add <MigrationName> \
  --project Modules/AssetsCrm/AssetsCrm.Infrastructure \
  --startup-project ClaroWeb/API

# Identity Module
dotnet ef migrations add <MigrationName> \
  --project Modules/Identity/Identity.Infrastructure \
  --startup-project ClaroWeb/API

# Notifications Module
dotnet ef migrations add <MigrationName> \
  --project Modules/Notifications/Notifications.Infrastructure \
  --startup-project ClaroWeb/API

# Apply migrations
dotnet ef database update \
  --project <Module>.Infrastructure \
  --startup-project ClaroWeb/API
```

## Architecture

This project follows **Clean Architecture** with a **Modular Monolith** approach:

### Layers (per module)

| Layer | Responsibility |
|-------|----------------|
| **Domain** | Entities, value objects, domain events |
| **Application** | Commands, Queries, Validators (CQRS via MediatR) |
| **Infrastructure** | DbContext, external services, repositories |
| **Api** | Controllers, middleware, configuration |

### CQRS Pattern

Commands and Queries use MediatR with nested handlers:

```csharp
public class EntityPostCommand : IRequest<string>
{
    public string Name { get; set; }

    public class Validator : AbstractValidator<EntityPostCommand> { }

    public class Handler : IRequestHandler<EntityPostCommand, string>
    {
        public async Task<string> Handle(EntityPostCommand request, CancellationToken ct)
        {
            // Implementation
        }
    }
}
```

## API Documentation

Swagger UI is available at `/swagger` when running the application.

## Contributing

1. Create a feature branch from `main`
2. Follow the existing code patterns and naming conventions
3. Ensure all changes follow Clean Architecture principles
4. Submit a pull request

## Documentation

- [CLAUDE.md](CLAUDE.md) - Detailed project guide for developers
- [TECH_DEBT.md](TECH_DEBT.md) - Technical debt tracking

## License

Proprietary - ClaroEg Solutions

## Support

For issues or questions, contact: Ahmedehap103@gmail.com
