# Interview Management System - Setup & Quick Start Guide

## Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **npm** (comes with Node.js)
- **Visual Studio Code** or any code editor

## Quick Start

### Option 1: Automated Setup (Windows)
```bash
setup.bat
```

### Option 2: Automated Setup (Mac/Linux)
```bash
chmod +x setup.sh
./setup.sh
```

### Option 3: Manual Setup

#### 1. Backend Setup
```bash
cd InterviewManagement.Backend

# Restore dependencies
dotnet restore

# Create database
dotnet ef database update

# Start the server
dotnet run
```
Backend will be available at: **https://localhost:5001**

#### 2. Frontend Setup
```bash
cd InterviewManagement.Frontend

# Install dependencies
npm install

# Start development server
npm run dev
```
Frontend will be available at: **http://localhost:3000**

## Default Configuration

The application uses SQLite by default with the database file `interview_management.db` in the backend folder.

### JWT Configuration
Located in `appsettings.json`:
```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-here-must-be-at-least-32-characters-long-for-security",
    "Issuer": "InterviewManagementAPI",
    "Audience": "InterviewManagementClient",
    "ExpirationMinutes": 60
  }
}
```

⚠️ **Important**: Change the `SecretKey` to a strong, random key for production.

## Login Credentials

After setup, you need to register new users. The app supports:
- **Candidate** role
- **HR** role  
- **Admin** role
- **SuperAdmin** role (only accessible via database or admin creation)

### Register a test account:
1. Go to http://localhost:3000/register
2. Fill in the form with:
   - First Name: Test
   - Last Name: User
   - Email: test@example.com
   - Password: SecurePassword123
   - Phone: 9876543210
   - Role: Candidate (select from dropdown)
3. Click Register
4. Login with your credentials

## API Documentation

Once the backend is running, view the Swagger API documentation at:
**https://localhost:5001/swagger**

## File Structure

```
InterviewManagement/
├── Backend/
│   ├── Models/        # Entity definitions
│   ├── DTOs/          # Data transfer objects
│   ├── Services/      # Business logic
│   ├── Controllers/   # API endpoints
│   ├── Repositories/  # Data access
│   ├── Auth/          # JWT & Password services
│   └── Data/          # Database context
│
└── Frontend/
    ├── src/
    │   ├── components/  # React components
    │   ├── pages/       # Page components
    │   ├── services/    # API calls
    │   ├── context/     # State management
    │   └── styles/      # CSS files
    └── package.json
```

## Development Workflow

### Backend Development
```bash
cd InterviewManagement.Backend

# Watch for changes and rebuild
dotnet watch run

# Run tests
dotnet test

# Add new migration
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Frontend Development
```bash
cd InterviewManagement.Frontend

# Development with hot reload
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview
```

## Database Management

### SQLite
The default database is SQLite. The `.db` file is created automatically in the backend root folder.

### Switch to SQL Server
To use SQL Server instead:

1. Update `Program.cs` in the backend:
```csharp
// Old (SQLite)
options.UseSqlite(connectionString)

// New (SQL Server)
options.UseSqlServer(connectionString)
```

2. Install SQL Server package:
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

3. Update connection string in `appsettings.json`:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=InterviewManagement;User Id=sa;Password=YOUR_PASSWORD;"
```

## Troubleshooting

### Port Already in Use
If port 5001 or 3000 is already in use:

**Backend**: Edit `Properties/launchSettings.json`
```json
"https": {
  "applicationUrl": "https://localhost:5002"
}
```

**Frontend**: Set port via environment
```bash
npm run dev -- --port 3001
```

### Database Errors
To reset the database:
```bash
cd InterviewManagement.Backend
dotnet ef database drop
dotnet ef database update
```

### CORS Issues
If you get CORS errors, check that:
1. Backend is running on the correct port
2. Frontend is making requests to the correct API URL
3. CORS is configured in `Program.cs`

## Building for Production

### Backend
```bash
cd InterviewManagement.Backend
dotnet publish -c Release -o publish
```

### Frontend
```bash
cd InterviewManagement.Frontend
npm run build
```

The `dist` folder contains the production-ready frontend files.

## Next Steps

1. **Implement Additional Features**:
   - Interview scheduling
   - File uploads
   - Reporting module
   - Email notifications

2. **Enhance Security**:
   - Configure HTTPS properly
   - Set strong JWT secrets
   - Implement rate limiting
   - Add CSRF protection

3. **Add Testing**:
   - Unit tests for services
   - Integration tests
   - E2E tests with Playwright

4. **Deploy**:
   - Docker containerization
   - Set up CI/CD pipeline
   - Deploy to cloud (Azure, AWS, etc.)

## Support

For detailed information:
- [Backend README](./InterviewManagement.Backend/README.md)
- [Frontend README](./InterviewManagement.Frontend/README.md)
- [Main README](./README.md)

---

**Happy coding!** 🚀
