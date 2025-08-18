Custodial Crypto Wallet Web API (ASP.NET Core 8)

Description

A simple backend for a custodial cryptocurrency wallet built with ASP.NET Core Web API (.NET 8). Implemented operations: create user, get balance, deposit, and withdraw funds. Data is stored in PostgreSQL using EF Core.

Requirements
- .NET SDK 8
- PostgreSQL 14+ (local or container)
- Docker (optional)

Solution structure
- CustodialCryptoWalletWebApi.Api — Web API, Swagger, DI, migration bootstrap
- CustodialCryptoWalletWebApi.Application — DTOs, interfaces, and business services
- CustodialCryptoWalletWebApi.Infrastructure — EF Core DbContext, repositories, migrations
- CustodialCryptoWalletWebApi.Domain — domain entities/enums/exceptions
- CustodialCryptoWalletWebApi.Tests — unit tests (MSTest)

Configuration
Connection string lookup order:
1. Environment variable POSTGRES_CONNECTION
2. appsettings.json → ConnectionStrings:Postgres

Development commands
1) Build and test
```
dotnet build
dotnet test
```

2) EF Core migrations
Locally (dotnet-ef tool installed in the manifest):
```
dotnet ef migrations add <Name> --project .\CustodialCryptoWalletWebApi.Infrastructure --startup-project .\CustodialCryptoWalletWebApi.Api --context CustodialCryptoWalletWebApi.Infrastructure.Persistence.AppDbContext --output-dir Persistence\Migrations
dotnet ef database update --project .\CustodialCryptoWalletWebApi.Infrastructure --startup-project .\CustodialCryptoWalletWebApi.Api --context CustodialCryptoWalletWebApi.Infrastructure.Persistence.AppDbContext
```
Note: db.Database.Migrate() is applied on application startup.

3) Run the API
```
cd CustodialCryptoWalletWebApi.Api
dotnet run
```
Swagger UI: [http://localhost:8080/swagger](http://localhost:8080/swagger) (see port mapping below for Docker)

Docker
Build image:
```
docker build -t custodial-wallet-api:latest .
```
Run (example overriding the connection string):
```
docker run --rm -p 8080:8080 -e POSTGRES_CONNECTION="Host=host.docker.internal;Port=5432;Database=custodial_wallet_db;Username=postgres;Password=postgres" custodial-wallet-api:latest
```
Swagger: [http://localhost:8080/swagger](http://localhost:8080/swagger)

Docker Compose (API + PostgreSQL)
```
docker compose up --build
```
By default, the following services will start:
- db (PostgreSQL 17, port 5432)
- api (port 8080, connects to db)

Stop and clean up resources:
```
docker compose down -v
```

Run tests inside a container:
```
docker compose run --build --no-deps --rm server dotnet test /source/CustodialCryptoWalletWebApi.Tests
```

Automatically update services as you edit and save your code:
```
docker compose watch
```

API endpoints
- POST /api/users
  Body: { "email": "user@example.com" }
  Response: { "userId": "guid", "email": "user@example.com", "balance": 0 }

- GET /api/users/{userId}/balance
  Response: { "userId": "guid", "balance": 10.5 }

- POST /api/users/{userId}/deposit
  Body: { "amount": 10.5 }
  Response: { "userId": "guid", "newBalance": 21.0 }

- POST /api/users/{userId}/withdraw
  Body: { "amount": 5 }
  Responses: success { "userId": "guid", "newBalance": 16.0 } or error { "error": "Insufficient funds" }

Quality notes
- DTO validation with DataAnnotations
- Logging via Microsoft.Extensions.Logging.ILogger
- Monetary amounts use decimal with precision (38,18)
- Repositories and UnitOfWork for clean architecture
- Migrations applied at startup (Migrate())

License
MIT




