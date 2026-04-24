# Interview Management System

A comprehensive full-stack web application for managing job applications and interview processes with role-based access control, built with React (frontend) and ASP.NET Core 8 (backend).

## 📋 Project Overview

This system enables:
- **Candidates** to apply for jobs, track interview progress, and manage offer documents
- **HR** to manage interviews, update candidate status, and provide feedback  
- **Admins** to manage users and companies
- **Super Admins** to have full system control including audit logs

## 🏗️ Project Structure

```
InterviewManagement/
├── InterviewManagement.Backend/     # ASP.NET Core 8 Web API
│   ├── Models/                      # Entity models
│   ├── DTOs/                        # Data Transfer Objects
│   ├── Controllers/                 # API endpoints
│   ├── Services/                    # Business logic
│   ├── Repositories/                # Data access layer
│   ├── Data/                        # DbContext
│   ├── Auth/                        # JWT and password services
│   ├── Middleware/                  # Custom middleware
│   ├── Utilities/                   # Helper utilities
│   ├── Program.cs                   # Application startup
│   ├── appsettings.json            # Configuration
│   └── InterviewManagement.Backend.csproj
│
└── InterviewManagement.Frontend/    # React application
    ├── src/
    │   ├── components/              # Reusable components
    │   ├── pages/                   # Page components
    │   ├── services/                # API service layers
    │   ├── hooks/                   # Custom React hooks
    │   ├── context/                 # React Context
    │   ├── utils/                   # Utility functions
    │   ├── styles/                  # CSS stylesheets
    │   ├── App.jsx                  # Main app component
    │   └── main.jsx                 # Entry point
    ├── public/                      # Static files
    ├── package.json                 # Dependencies
    ├── vite.config.js              # Vite configuration
    └── README.md
```

## 🔧 Core Features

### Entity Models
- **User** - Users with roles (Candidate, HR, Admin, SuperAdmin)
- **CandidateProfile** - Candidate-specific information
- **HRProfile** - HR-specific information
- **Company** - Company details with ratings
- **JobApplication** - Job application tracking
- **Interview** - Interview scheduling and tracking
- **InterviewRound** - Round-wise interview tracking
- **InterviewQuestion** - Questions and answers per interview
- **OfferDocument** - Offer document management
- **StatusHistory** - Application status history
- **AuditLog** - System audit logs

### Authentication & Authorization
- JWT-based authentication
- Role-based access control (RBAC)
- Secure password hashing
- Token refresh mechanism

### Backend Features
- Clean architecture with Controllers, Services, Repositories, DTOs
- Entity Framework Core with SQLite (switchable to SQL Server)
- Swagger/OpenAPI documentation
- Pagination and filtering
- Audit logging
- Error handling and validation

### Frontend Features
- React 18 with Hooks and functional components
- Protected routes with role-based access
- Responsive design
- Authentication context
- API service layer with Axios interceptors
- Support for drag-and-drop widgets (Recharts for charts)
- TypeScript support (optional)

## 🚀 Getting Started

### Backend Setup

1. Navigate to backend folder:
```bash
cd InterviewManagement.Backend
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update configuration in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=interview_management.db"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-here-must-be-at-least-32-characters-long",
    "Issuer": "InterviewManagementAPI",
    "Audience": "InterviewManagementClient"
  }
}
```

4. Create database:
```bash
dotnet ef database update
```

5. Run the application:
```bash
dotnet run
```

Backend runs on: `https://localhost:5001`

### Frontend Setup

1. Navigate to frontend folder:
```bash
cd InterviewManagement.Frontend
```

2. Install dependencies:
```bash
npm install
```

3. Start development server:
```bash
npm run dev
```

Frontend runs on: `http://localhost:3000`

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `GET /api/auth/me` - Get current user

### Job Applications
- `GET /api/jobapplications/{id}` - Get application by ID
- `GET /api/jobapplications/candidate/{candidateId}` - Get candidate applications
- `GET /api/jobapplications/company/{companyId}` - Get company applications
- `POST /api/jobapplications` - Create application
- `PUT /api/jobapplications/{id}` - Update application
- `DELETE /api/jobapplications/{id}` - Delete application
- `GET /api/jobapplications` - Get paginated applications

### Companies
- `GET /api/companies/{id}` - Get company
- `GET /api/companies` - Get all companies
- `POST /api/companies` - Create company (Admin/SuperAdmin)
- `PUT /api/companies/{id}` - Update company (Admin/SuperAdmin)
- `DELETE /api/companies/{id}` - Delete company (SuperAdmin)
- `GET /api/companies/search` - Search companies

## 🔐 Database Configuration

### SQLite (Default)
Connection string: `Data Source=interview_management.db`

### SQL Server
Update `Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
);
```

## 🎯 User Roles & Permissions

| Role | Permissions |
|------|-------------|
| **Candidate** | Create/view own applications, view interview status, upload offer documents |
| **HR** | Manage interviews, update candidate status, provide feedback |
| **Admin** | Manage users and companies |
| **SuperAdmin** | Full system control, view audit logs, create admins |

## 📦 Dependencies

### Backend
- Entity Framework Core 8.0
- ASP.NET Core 8.0
- JWT Bearer
- Swagger/Swashbuckle

### Frontend
- React 18
- React Router v6
- Axios
- Recharts
- React DND
- Vite

## 🧪 Testing

### Backend Unit Tests
```bash
cd InterviewManagement.Backend
dotnet test
```

### Frontend Tests
```bash
cd InterviewManagement.Frontend
npm run test
```

## 📝 Environment Variables

Frontend `.env`:
```
REACT_APP_API_URL=https://localhost:5001/api
```

## 🔒 Security Considerations

- JWT tokens with secure signing
- Password hashing with PBKDF2
- CORS configured for frontend
- Role-based authorization
- Audit logging for sensitive operations
- HTTPS recommended for production

## 🚦 Next Steps

### Recommended Implementation Order

1. **Complete Interview Management Services**
   - InterviewService
   - InterviewRoundService
   - InterviewQuestionService

2. **Build More Frontend Components**
   - CandidateDashboard
   - HRDashboard
   - AdminDashboard
   - JobApplicationForm
   - InterviewTracker
   - ReportingModule

3. **Implement Reporting Module**
   - Dashboard with charts and analytics
   - Export to PDF/Excel
   - Filtering and search

4. **Add Advanced Features**
   - File upload for offer documents
   - Email notifications
   - Calendar integration
   - Search and advanced filtering

5. **Testing & Deployment**
   - Unit tests
   - Integration tests
   - E2E tests
   - Docker containerization
   - CI/CD pipeline

## 📄 License

This project is provided as-is for educational purposes.

## 👥 Contributing

Feel free to extend this application with additional features!

## 📞 Support

For questions or issues, please refer to the individual README files in backend and frontend folders.
