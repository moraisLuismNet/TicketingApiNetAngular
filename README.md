# TicketingApiNetAngular

A comprehensive, full-stack Ticketing System built with **.NET 8** and **Angular 20**. This project demonstrates a production-ready architecture featuring Clean Architecture principles, CQRS pattern, and multi-database support.

---

## 🚀 Key Features

### 🛒 Customer Experience
- **Ticket Submission**: Users can easily create tickets with titles, descriptions, and attachments.
- **Real-time Tracking**: Monitor ticket status (Open, In Progress, Closed) and priority (Low, Medium, High).
- **Communication**: Interactive comment system for seamless communication with support agents.
- **Attachment Support**: Upload screenshots or documents to provide better context (Local or Cloudinary storage).

### 🛡️ Administration & Management
- **Role-Based Access**: Specialized views and permissions for Admins, Agents, and Customers.
- **Ticket Lifecycle**: Full control over ticket assignment, status updates, and priority changes.
- **Advanced Dashboard**: Paginated lists and filtering options to manage high volumes of tickets efficiently.

### ⚙️ System Features
- **Clean Architecture**: Decoupled layers (Domain, Application, Infrastructure, Api) for better maintainability.
- **CQRS Pattern**: Separation of reads and writes using **MediatR**.
- **Multi-DB Support**: Flexible persistence layer supporting SQL Server, PostgreSQL, MySQL, SQLite, and MongoDB.
- **Security**: JWT-based authentication, password hashing with BCrypt, and role-based authorization.
- **Email Notifications**: Integrated with **Brevo** for automated ticket status updates.

---

## 🛠️ Technology Stack

### Backend
- **Framework**: .NET 8 (C#)
- **Persistence**: EF Core & MongoDB Driver
- **Messaging**: MediatR (CQRS)
- **Validation**: FluentValidation
- **Security**: JWT & BCrypt

### Frontend
- **Framework**: Angular 20
- **Language**: TypeScript 5.8
- **Styling**: Vanilla CSS (Modern, Responsive Design)
- **State Management**: RxJS

---

## 📂 Project Structure

```text
TicketingApiNetAngular/
├── TicketingApiNet/       # .NET 8 Backend (Clean Architecture)
│   ├── Domain/            # Entities, Enums, Interfaces
│   ├── Application/       # Business Logic, DTOs, CQRS
│   ├── Infrastructure/    # Persistence, Email, Security
│   └── Api/               # Controllers, Config, Middlewares
├── TicketingAngular/      # Angular 20 Frontend
│   ├── src/app/core/      # Services, Models, Guards
│   ├── src/app/features/  # Auth, Tickets, Dashboard
│   └── src/app/shared/    # Layouts, Components
├── docker-compose.yml     # Container orchestration
└── .env                   # Environment variables
```

---

## ⚙️ Getting Started

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)

### Quick Start (Docker)
The easiest way to run the entire stack is using Docker Compose. This will spin up the SQL Server database, the .NET API, and the Angular frontend.

#### 1. Configure Environment
Create a `.env` file in the root directory and provide your credentials (see `.env.template` if available):
```env
BREVO_API_KEY=your_brevo_api_key
CLOUDINARY_CLOUD_NAME=your_cloud_name
CLOUDINARY_API_KEY=your_api_key
CLOUDINARY_API_SECRET=your_api_secret
```

#### 2. Run with Docker Compose
You can start the system using the following command:
```bash
docker-compose up -d --build
```
- `-d`: Runs containers in the background (detached mode).
- `--build`: Forces a rebuild of the images.

#### 3. Automated Script (Bash)
If you are on a system that supports Bash, you can use the provided startup script:
```bash
./start.sh
```
*This script starts the containers and automatically opens the browser at the correct address.*

#### 4. Access the Application
- **Frontend**: [http://localhost:4200](http://localhost:4200)
- **Backend API (Swagger)**: [http://localhost:5265/swagger](http://localhost:5265/swagger)
- **SQL Server**: `localhost,1433` (User: `sa`, Password: `YourStrongPassword123!`)

### Development Commands

**Backend:**
```bash
cd TicketingApiNet
dotnet run --project TicketingApiNet.Api
```

**Frontend:**
```bash
cd TicketingAngular
npm install
npm start
```

---

## 🔐 Default Credentials (Seeded)

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@ticketing.com` | `Admin123!` |
| **Agent** | `agent@ticketing.com` | `Agent123!` |
| **Customer** | `customer@ticketing.com` | `Customer123!` |

---

## 📸 Screenshots

### Backend
<kbd>
  <img src="TicketingApiNet/img/TicketingApiNet.png" width="90%" alt="TicketingApiNet">
</kbd>

### Frontend 
| | | |
| :---: | :---: | :---: |
| <kbd><img src="TicketingAngular/img/01.png" width="40%" height="90%" alt="TicketingAngular_01"></kbd> | <kbd><img src="TicketingAngular/img/02.png" width="40%" height="90%" alt="TicketingAngular_02"></kbd> | <kbd><img src="TicketingAngular/img/03.png" width="90%" height="90%" alt="TicketingAngular_03"></kbd> |
| <kbd><img src="TicketingAngular/img/04.png" width="90%" height="90%" alt="TicketingAngular_04"></kbd> | <kbd><img src="TicketingAngular/img/05.png" width="110%" height="90%" alt="TicketingAngular_05"></kbd> | <kbd><img src="TicketingAngular/img/06.png" width="110%" height="90%" alt="TicketingAngular_06"></kbd> |
| <kbd><img src="TicketingAngular/img/07.png" width="90%" height="90%" alt="TicketingAngular_07"></kbd> | <kbd><img src="TicketingAngular/img/08.png" width="90%" height="90%" alt="TicketingAngular_08"></kbd> | <kbd><img src="TicketingAngular/img/09.png" width="90%" height="90%" alt="TicketingAngular_09"></kbd> |
| <kbd><img src="TicketingAngular/img/10.png" width="90%" height="90%" alt="TicketingAngular_10"></kbd> 

---

## 🔗 Links

- [Backend Documentation](TicketingApiNet/README.md)
- [Frontend Documentation](TicketingAngular/README.md)
- [DeepWiki Project Page](https://deepwiki.com/moraisLuismNet/TicketingApiNetAngular)

---

Developed by [moraisLuismNet](https://github.com/moraisLuismNet)
