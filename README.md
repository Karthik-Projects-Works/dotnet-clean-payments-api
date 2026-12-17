# PaymentLedger Clean API (.NET 8)

A reference **ASP.NET Core 8 Web API** demonstrating **Clean Architecture**, **JWT Bearer authentication**, **Entity Framework Core** (InMemory for quick local demo / SQL Server ready), **XUnit + Moq** unit tests, **Docker** multi-stage build, and **GitHub Actions CI**.

> Built by **Karthik T** as a clean, original public architecture sample (contains zero client or employer code).

## Architecture

```
src/
├── PaymentLedger.Domain/          # Entities (Account, Transaction) & Repository Interfaces
├── PaymentLedger.Application/     # DTOs, Service Interfaces & Business Logic (PaymentService)
├── PaymentLedger.Infrastructure/  # EF Core AppDbContext, Repositories, JWT Token Generator
└── PaymentLedger.Api/             # Controllers, JWT Auth Middleware, Swagger, Health Check
tests/
└── PaymentLedger.UnitTests/       # XUnit + Moq unit tests for transfer & validation rules
```

## Key Features
- **Clean Architecture & SOLID:** Strict dependency direction (`Api -> Application -> Domain`, `Infrastructure -> Application -> Domain`).
- **JWT Authentication:** `/api/auth/token` issues signed JWT Bearer tokens protecting `/api/payments/*` endpoints.
- **EF Core Persistence:** Runs out of the box with EF Core InMemory; switches to **SQL Server** automatically when `ConnectionStrings:DefaultConnection` is configured.
- **Automated Testing:** XUnit unit tests covering successful transfers, insufficient funds, negative/zero amounts, and cross-currency guards.
- **Containerized & CI-Ready:** Multi-stage `Dockerfile` and `.github/workflows/ci.yml`.

## Run Locally

```bash
dotnet restore
dotnet test

# one-time: set the signing key and operator login (stored outside the repo)
dotnet user-secrets set "Jwt:Key" "<random string, 32+ characters>" --project src/PaymentLedger.Api
dotnet user-secrets set "Auth:Username" "<username>" --project src/PaymentLedger.Api
dotnet user-secrets set "Auth:Password" "<password>" --project src/PaymentLedger.Api

dotnet run --project src/PaymentLedger.Api
```

Open Swagger UI at `http://localhost:5000/swagger` (or the port printed in the console):
1. Call `POST /api/auth/token` with the username and password you set above to get a JWT. The API refuses to start if these settings are missing.
2. Click **Authorize** in Swagger and paste `Bearer <token>`.
3. Create accounts via `POST /api/payments/accounts` and transfer funds via `POST /api/payments/transfer`.

## Run with Docker

```bash
docker build -t payment-ledger-api .
docker run -p 8080:8080 \
  -e Jwt__Key="<random string, 32+ characters>" \
  -e Auth__Username="<username>" \
  -e Auth__Password="<password>" \
  payment-ledger-api
```
