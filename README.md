# PaymentLedger Clean API (.NET 10 LTS)

[![.NET CI](https://github.com/Karthik-Projects-Works/dotnet-clean-payments-api/actions/workflows/ci.yml/badge.svg)](https://github.com/Karthik-Projects-Works/dotnet-clean-payments-api/actions/workflows/ci.yml)
[![.NET 10 LTS](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A reference **ASP.NET Core 10 Web API** demonstrating **Clean Architecture**, **JWT Bearer authentication** with fail-closed startup secret validation, **Entity Framework Core** (InMemory for quick local demo / SQL Server ready), **xUnit + Moq** unit tests, **`WebApplicationFactory` integration tests**, **Docker** multi-stage build, and **GitHub Actions CI**.

> Built by **Karthik T** ([karthik-dotnet.vercel.app](https://karthik-dotnet.vercel.app) · [LinkedIn](https://www.linkedin.com/in/karthik-t-82b8b492/)) as a clean, original public architecture sample (contains zero client or employer code).

> **Sample scope:** This is an educational payment-ledger reference, not a production payment gateway. The default in-memory database is non-durable; use synthetic data only.

## Architecture

```mermaid
flowchart LR
    API["PaymentLedger.Api<br/>Controllers · JWT · Swagger"] --> APP["PaymentLedger.Application<br/>DTOs · PaymentService"]
    INFRA["PaymentLedger.Infrastructure<br/>EF Core · Repositories · JWT"] --> APP
    APP --> DOM["PaymentLedger.Domain<br/>Entities · Interfaces"]
    INFRA --> DOM
    TEST["PaymentLedger.UnitTests<br/>xUnit · Moq · WebApplicationFactory"] --> API
```

```
src/
├── PaymentLedger.Domain/          # Entities (Account, Transaction) & Repository Interfaces
├── PaymentLedger.Application/     # DTOs, Service Interfaces & Business Logic (PaymentService)
├── PaymentLedger.Infrastructure/  # EF Core AppDbContext, Repositories, JWT Token Generator
└── PaymentLedger.Api/             # Controllers, JWT Auth Middleware, Swagger, Health Check
tests/
└── PaymentLedger.UnitTests/       # xUnit + Moq unit tests & WebApplicationFactory auth tests
```

## Key Features
- **Clean Architecture & SOLID:** Strict dependency direction (`Api -> Application -> Domain`, `Infrastructure -> Application -> Domain`).
- **Secure JWT Auth (Fail-Closed):** Refuses to start if `Jwt:Key` (32+ bytes), `Auth:Username`, or `Auth:Password` is missing; validates credentials using constant-time SHA-256 comparison (`CryptographicOperations.FixedTimeEquals`).
- **EF Core Persistence:** Runs out of the box with EF Core InMemory; switches to **SQL Server** automatically when `ConnectionStrings:DefaultConnection` is configured.
- **Automated Testing:** Unit tests covering transfers, insufficient funds, negative/zero amounts, and cross-currency guards, plus HTTP integration tests for auth enforcement.
- **Containerized & CI-Ready:** Multi-stage `Dockerfile`, `.dockerignore`, and `.github/workflows/ci.yml`.

## Run Locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) before running the commands below.

```bash
dotnet restore
dotnet test

# one-time: set the signing key and operator login (stored outside the repo)
dotnet user-secrets set "Jwt:Key" "<random string, 32+ characters>" --project src/PaymentLedger.Api
dotnet user-secrets set "Auth:Username" "<username>" --project src/PaymentLedger.Api
dotnet user-secrets set "Auth:Password" "<password>" --project src/PaymentLedger.Api

dotnet run --project src/PaymentLedger.Api
```

Open Swagger UI at `http://localhost:5079/swagger` (or the port printed in the console):
1. Call `POST /api/auth/token` with the username and password you set above to get a JWT. The API refuses to start if these settings are missing.
2. Click **Authorize** in Swagger and paste the access token (Swagger adds the `Bearer` prefix).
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

## Project Governance

See [CONTRIBUTING.md](CONTRIBUTING.md) for changes and [SECURITY.md](SECURITY.md) for reporting vulnerabilities.

## License
MIT © [Karthik T](https://github.com/Karthik-Projects-Works)
