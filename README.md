# Voltex — Electronics E-Commerce API

Voltex is an electronics e-commerce backend built with **ASP.NET Core 10**. It provides RESTful APIs for product catalog management, authentication, shopping cart operations, order processing, and online payments through Paymob.

The project was built as a hands-on learning project to explore backend development, layered architecture, database management, authentication, caching, and third-party payment integration.

## Features

### Product & Category Management
- Product and category CRUD operations.
- Product search, filtering, sorting, and pagination.
- Product image upload and management.
- Role-based access control for administrative operations.

### Authentication & Authorization
- User registration and login.
- JWT-based authentication.
- Refresh token rotation and revocation.
- Email confirmation and password reset.
- Role-based authorization using ASP.NET Core Identity.

### Shopping Cart
- Redis-based shopping cart storage.
- Add, update, retrieve, and remove cart items.

### Order Management
- Create orders from the shopping cart.
- Store shipping information and selected delivery methods.
- Retrieve order history and order details.
- Stock availability checks and stock deduction after successful payment.

### Payment Integration
- Paymob payment intention integration.
- Hosted checkout flow.
- Payment webhook handling.
- HMAC signature verification.
- Payment status synchronization.
- Payment retry support.

### Additional Features
- Centralized exception handling.
- Structured logging with Serilog.
- API versioning.
- Rate limiting.
- Security-related HTTP headers.
- Correlation ID middleware.

## Tech Stack

| Category | Technologies |
|---|---|
| Language | C# |
| Framework | ASP.NET Core 10 |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity, JWT |
| Caching | Redis |
| Payment Gateway | Paymob |
| Logging | Serilog |
| API Documentation | Swagger / OpenAPI |
| Testing | xUnit, Moq, FluentAssertions |

## Architecture

Voltex follows a **Layered Architecture** that separates API concerns, core application logic, and infrastructure implementations.

```text
Voltex/
│
├── src/
│   ├── Voltex.API/
│   ├── Voltex.Core/
│   └── Voltex.Infrastructure/
│
├── test/
│   └── Voltext.Test/
│
└── Voltex.slnx
```

### Layer Responsibilities

**Voltex.API**
- HTTP endpoints and controllers.
- Request handling and response formatting.
- Middleware and API configuration.
- Authentication and authorization configuration.

**Voltex.Core**
- Domain entities.
- DTOs.
- Repository and service interfaces.
- Shared application types and contracts.

**Voltex.Infrastructure**
- Entity Framework Core and PostgreSQL integration.
- Repository implementations and Unit of Work.
- Redis integration.
- Image and email services.
- Paymob integration.

**Voltext.Test**
- Unit tests for selected application components.

### Dependency Flow

```text
Voltex.API
    ├── Voltex.Core
    └── Voltex.Infrastructure
              └── Voltex.Core
```

Infrastructure implements the abstractions defined in Core, while the API composes the application through dependency injection.

## Getting Started

### Prerequisites

Make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- PostgreSQL
- Redis
- A Paymob account and API credentials for payment testing.

### 1. Clone the repository

```bash
git clone https://github.com/omaronline3000/Voltex.git
cd Voltex
```

### 2. Configure application settings

Configure the required settings using .NET User Secrets or environment variables.

The application requires configuration for:

- PostgreSQL connection string: `ConnectionStrings:Postgres`
- Redis connection string: `ConnectionStrings:redis`
- JWT settings: `JWT`
- Email settings: `EmailSettings`
- Paymob credentials and callback URLs: `Paymob`
- Initial administrator account: `AdminData`

Never commit real credentials, passwords, API keys, or signing secrets to source control.

### 3. Restore dependencies

```bash
dotnet restore Voltex.slnx
```

### 4. Apply database migrations

From the repository root:

```bash
dotnet ef database update \
  --project src/Voltex.Infrastructure \
  --startup-project src/Voltex.API
```

Make sure the database connection string is configured before applying migrations.

### 5. Run the API

```bash
dotnet run --project src/Voltex.API
```

Swagger UI is enabled in the Development environment.

### 6. Run tests

```bash
dotnet test Voltex.slnx
```

## Payment Flow

Voltex integrates with Paymob using a hosted checkout flow.

1. The customer initiates payment for an order.
2. The API creates a payment intention through Paymob.
3. The API returns the hosted checkout URL.
4. The customer completes the payment on Paymob's checkout page.
5. Paymob sends a server-to-server webhook notification.
6. The API verifies the webhook HMAC signature.
7. The order payment status and product stock are updated based on the payment result.

The webhook endpoint must be reachable by Paymob to receive payment notifications.

## Testing

The test project uses:

- xUnit
- Moq
- FluentAssertions

Current tests cover selected Product Controller behaviors.

## Project Status

Voltex is a learning and portfolio project focused on building a functional e-commerce backend and gaining practical experience with ASP.NET Core and backend development.

It is not intended to be a production-ready commercial platform. Some areas can be extended with additional integration testing, deployment configuration, and production hardening.

## License

No license has been added yet. All rights are reserved by the repository owner unless a license is explicitly added.
