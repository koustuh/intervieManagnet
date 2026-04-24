# Interview Management System - Backend

ASP.NET Core 8 Web API with Entity Framework Core, JWT Authentication, and SQLite

## Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio Code or Visual Studio

### Installation

1. Navigate to the backend folder:
```bash
cd InterviewManagement.Backend
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update the database:
```bash
dotnet ef database update
```

### Running the Application

```bash
dotnet run
```

The API will be available at `https://localhost:5001` (or the configured port)

Swagger documentation: `https://localhost:5001/swagger`

## Architecture

- **Models**: Entity models for the database
- **DTOs**: Data Transfer Objects for API requests/responses
- **Controllers**: API endpoints
- **Services**: Business logic
- **Repositories**: Data access layer
- **Data**: Entity Framework Core DbContext
- **Auth**: JWT token service and password hashing

## API Endpoints

- `/api/auth/login` - User login
- `/api/auth/register` - User registration
- `/api/auth/me` - Get current user
- `/api/jobapplications` - Job application endpoints
- `/api/companies` - Company endpoints

## Database

SQLite is used by default. To switch to SQL Server, update the connection string and DbContext configuration in Program.cs.
