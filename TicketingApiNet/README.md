# TicketingApiNet

A production-ready Ticketing System API built with **.NET 8** following **Clean Architecture** principles. This system is designed for high extensibility, supporting multiple database providers and modern security practices.

## 🏗 Architecture

The project is organized into four main layers:

- **Domain**: Contains enterprise logic, entities, enums, and interfaces.
- **Application**: Contains business logic, DTOs, MediatR commands/queries, and service interfaces.
- **Infrastructure**: Implements external concerns like database persistence (EF Core & MongoDB), email services (Brevo), and authentication (JWT).
- **Api**: The entry point, containing controllers, middleware, and configuration.

## 🚀 Key Features

- **Multi-Database Support**: Seamlessly switch between SQL Server, MySQL, PostgreSQL, SQLite, and MongoDB via configuration.
- **CQRS Pattern**: Implementation of Commands and Queries using **MediatR**.
- **Security**: 
  - JWT Authentication with role-based authorization (Admin, Agent, Customer).
  - Password hashing using **BCrypt**.
  - Rate limiting and centralized exception handling.
- **Advanced Querying**: Standardized DTOs for Pagination, Filtering, and Searching.
- **Email Integration**: Integrated with **Brevo** for notifications.
- **Automatic Seeding**: Database is pre-populated with sample users and tickets on first run.

## 🛠 Tech Stack

- **Runtime**: .NET 8
- **ORM**: Entity Framework Core & MongoDB Driver
- **Validation**: Data Annotations
- **Logging**: Microsoft.Extensions.Logging
- **Documentation**: Swagger/OpenAPI

## 🏁 Getting Started

### Configuration
Update the `appsettings.json` file in the `TicketingApiNet.Api` project with your credentials:

```json
"DatabaseSettings": {
  "Provider": "SqlServer",
  "ConnectionStrings": {
    "SqlServer": "Your_Connection_String",
    "MongoDB": "Your_Mongo_URL"
  }
},
"JwtSettings": {
  "Secret": "Your_Secret_Key",
  "Issuer": "TicketingApiNet",
  "Audience": "TicketingApiNetUser"
},
"EmailConfiguration": {
  "FromEmail": "your-email@example.com",
  "BrevoApiKey": "your-api-key"
}
```

### Database Initialization
Run the following command to apply migrations and create the database:

```bash
dotnet ef database update --project TicketingApiNet.Infrastructure --startup-project TicketingApiNet.Api
```
## 📸 Screenshots

<kbd>
  <img src="img/TicketingApiNet.png" width="90%" alt="TicketingApiNet">
</kbd>
### Database Relationship Diagram

<kbd>
  <img src="img/TicketingDB.png" width="80%" alt="TicketingDB">
</kbd>

### Running the Application
```bash
dotnet run --project TicketingApiNet.Api
```

## 🔐 Default Credentials
On the first run, the system seeds the following accounts:

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@ticketing.com` | `Admin123!` |
| **Agent** | `agent@ticketing.com` | `Agent123!` |
| **Customer** | `customer@ticketing.com` | `Customer123!` |

## 📝 Testing
- **Swagger UI**: Access `https://localhost:<port>/swagger` to interact with the API.
- **HTTP Files**: Explore `api_test.http` in the Api project for pre-configured requests.

[DeepWiki moraisLuismNet/TicketingApiNet](https://deepwiki.com/moraisLuismNet/TicketingApiNet)
