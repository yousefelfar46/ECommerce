# E-Commerce - RESTful Web API

A backend API for an e-commerce store: product catalog, basket, orders, payments, and user accounts. Built with ASP.NET Core Web API on .NET 10 using a layered (clean) architecture.

## Overview

This project is part of my journey toward becoming a .NET Backend Developer. It is a learning project in active development where I apply backend patterns (Repository, Unit of Work, Specification) and integrate real infrastructure: SQL Server, Redis, and Stripe.

## Features

- **Product catalog** - products, brands, and types with filtering, searching, sorting, and pagination via the Specification pattern
- **Basket** - server-side shopping basket stored in Redis
- **Orders** - order creation with delivery methods and order history per user
- **Payments** - Stripe PaymentIntent integration with a webhook endpoint that verifies Stripe signatures
- **User accounts** - ASP.NET Core Identity with JWT token generation and role claims
- **Caching** - Redis-backed response caching via a custom attribute
- **API documentation** - Swagger/OpenAPI

## Tech Stack

- C#, ASP.NET 10, ASP.NET Core Web API
- Entity Framework Core, SQL Server
- Redis (StackExchange.Redis)
- Stripe.net
- ASP.NET Core Identity, JWT
- AutoMapper
- Swashbuckle (Swagger)

## Architecture

| Project | Responsibility |
| --- | --- |
| `ECommerce.Domain` | Entities and repository/UoW contracts |
| `ECommerce.Application` | Services, DTOs, specifications, mapping profiles |
| `ECommerce.Infrastructure` | EF Core contexts and migrations, repositories, Stripe gateway, Identity, Redis |
| `ECommerce.API` | Controllers, middleware, configuration |

Patterns used: Generic Repository, Unit of Work, Specification, Dependency Injection, AutoMapper, options pattern for settings.

Two EF Core contexts keep domain data and identity data separate: `StoreDbContext` and `StoreIdentityDbContext`.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Redis (default connection string expects `localhost`)
- Stripe test keys (use test mode only for this project - it is not set up for real payments)

### Configuration and run

Keep secrets out of the repo; these steps use [user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets). Run everything from the repository root:

```bash
git clone https://github.com/yousefelfar46/ECommerce.git
cd ECommerce

dotnet user-secrets init --project ECommerce.API/ECommerce.API.csproj
dotnet user-secrets set --project ECommerce.API/ECommerce.API.csproj "ConnectionStrings:DefaultConnection" "<your-sql-server-connection>"
dotnet user-secrets set --project ECommerce.API/ECommerce.API.csproj "ConnectionStrings:IdentityConnection" "<your-identity-db-connection>"
dotnet user-secrets set --project ECommerce.API/ECommerce.API.csproj "ConnectionStrings:RedisConnection" "localhost"
dotnet user-secrets set --project ECommerce.API/ECommerce.API.csproj "Stripe:SecretKey" "<stripe-test-secret-key>"
dotnet user-secrets set --project ECommerce.API/ECommerce.API.csproj "Stripe:WebhookSecret" "<stripe-cli-or-dashboard-webhook-secret>"

dotnet run --project ECommerce.API/ECommerce.API.csproj
```

On startup the app applies pending migrations for both contexts and seeds catalog and identity data automatically. In the Development environment, Swagger UI is at `/swagger` on the URL printed in the console (e.g. `https://localhost:7083/swagger`) - the browser does not open automatically.

For local payment-webhook testing, forward events with the Stripe CLI: `stripe listen --forward-to <local-url>/api/Payments/webhook`.
