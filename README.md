# Voltex — Electronics E-Commerce API

Voltex is an electronics e-commerce backend built with **ASP.NET Core 10**, providing RESTful APIs for product catalog management, authentication, shopping cart operations, order processing, and online payments through Paymob.

This project was developed as a hands-on learning experience to explore backend engineering concepts, layered architecture, database management, authentication, caching, security, and third-party integrations.

## Features

### Product & Category Management
- Product and category CRUD operations.
- Product search, filtering, sorting, and pagination.
- Product image upload and file management.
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
- Shipping information and delivery method selection.
- Order history and order details.
- Stock availability checks.
- Stock deduction after successful payment.

### Payment Integration
- Paymob payment intention integration.
- Hosted checkout flow.
- Payment webhook handling.
- HMAC signature verification.
- Payment status synchronization.
- Payment retry support.

## Architecture & Backend Engineering

Voltex follows a **Layered Architecture**, separating API concerns, core application logic, and infrastructure implementations.

- Repository Pattern and Unit of Work.
- Dependency Injection.
- AutoMapper for object mapping.
- Consistent API success responses using a generic response wrapper.
- ProblemDetails for error responses.
- Custom middleware for request processing and security headers.

### Project Structure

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
- Custom middleware.
- Authentication, authorization, and API configuration.
- API versioning and rate limiting.

**Voltex.Core**
- Domain entities.
- Data Transfer Objects (DTOs).
- Repository and service interfaces.
- Shared application types and contracts.

**Voltex.Infrastructure**
- Entity Framework Core and PostgreSQL integration.
- Repository implementations and Unit of Work.
- Redis integration.
- Email and image management services.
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

## API Capabilities

- URL-based API Versioning.
- Global Rate Limiting using a Fixed Window policy.
- Configurable CORS Policy.
- Filtering, Sorting, Searching, and Pagination.
- Consistent success and error response structures.

## Security

- JWT Authentication and Role-Based Authorization.
- Refresh Token Rotation and Revocation.
- Email Confirmation and Password Reset.
- Security Headers, including:
  - Content Security Policy (CSP).
  - X-Frame-Options for Clickjacking protection.
  - X-Content-Type-Options.
  - Referrer-Policy.
- No-store caching policy for account-related responses.
- HTTPS security configuration through HSTS outside Development.

## Infrastructure & Integrations

| Component | Technology |
|---|---|
| Framework | ASP.NET Core 10 |
| Language | C# |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Caching | Redis |
| Authentication | ASP.NET Core Identity & JWT |
| Security | ASP.NET Rate Limiter Middleware & CORS plicies |
| Payment Gateway | Paymob |
| Email Service | MailKit & SMTP |
| Logging | Serilog |
| Object Mapping | AutoMapper |
| API Documentation | Swagger / OpenAPI |
| Testing | xUnit, Moq, FluentAssertions |

### Logging & Request Tracking

- Structured logging with Serilog.
- Request logging.
- Custom Correlation ID middleware.
- Correlation IDs are accepted from incoming requests or generated when missing, then returned in response headers and included in the logging context.

### File Management

- Product image upload.
- Image storage using the file system.
- Image metadata stored in PostgreSQL.
- Static file serving for product images.

## Testing

The project uses:

- **xUnit** for unit testing.
- **Moq** for dependency mocking.
- **FluentAssertions** for expressive assertions.

Tests follow the Arrange–Act–Assert (AAA) pattern and cover selected controller behaviors.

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

### 2. Configure Application Settings

Configure the required settings using .NET User Secrets or environment variables.

The application requires configuration for:

- `ConnectionStrings:Postgres`
- `ConnectionStrings:redis`
- `JWT`
- `EmailSettings`
- `Paymob`
- `AdminData`

These settings include database credentials, JWT signing configuration, email credentials, Paymob credentials, and initial administrator configuration.

**Never commit real credentials, passwords, API keys, or signing secrets to source control.**

### 3. Restore Dependencies

```bash
dotnet restore Voltex.slnx
```

### 4. Apply Database Migrations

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

### 6. Run Tests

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

## Project Status

Voltex is a learning and portfolio project focused on building a functional electronics e-commerce backend and gaining practical experience with ASP.NET Core and backend development.

It is not intended to be a production-ready commercial platform. Additional integration testing, deployment configuration, and production hardening can be introduced as future improvements.

## License

No license has been added yet. All rights are reserved by the repository owner unless a license is explicitly added.
