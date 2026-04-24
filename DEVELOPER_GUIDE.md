# Interview Management System - Complete Developer Guide

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        FRONTEND (React 18)                       │
│                      Port: 3000 (localhost)                      │
├─────────────────────────────────────────────────────────────────┤
│  Components | Pages | Services | Context | Hooks | Utilities    │
│                                                                   │
│  - Login/Register Pages                                          │
│  - Role-based Dashboards (Candidate, HR, Admin)                 │
│  - Job Application Management                                    │
│  - Interview Tracking                                            │
│  - Reporting & Analytics                                         │
└──────────────────────────┬──────────────────────────────────────┘
                           │
                    REST API (HTTPS)
                    Axios with JWT
                           │
┌──────────────────────────▼──────────────────────────────────────┐
│                  BACKEND (ASP.NET Core 8)                        │
│                    Port: 5001 (localhost)                        │
├──────────────────────────────────────────────────────────────────┤
│                          Controllers                             │
│  ┌──────────┬─────────┬──────────┬──────────┬─────────┐         │
│  │   Auth   │  Users  │Companies │  JobApps │Interview│         │
│  └──────────┴─────────┴──────────┴──────────┴─────────┘         │
│                          Services                                │
│  ┌──────────┬─────────┬──────────┬──────────┬─────────┐         │
│  │   Auth   │  User   │Company   │JobApp    │Interview│         │
│  └──────────┴─────────┴──────────┴──────────┴─────────┘         │
│                        Repositories                              │
│  ┌──────────┬─────────┬──────────┬──────────┬─────────┐         │
│  │   User   │Company  │JobApp    │Interview │ AuditLog│         │
│  └──────────┴─────────┴──────────┴──────────┴─────────┘         │
│                                                                   │
│                   Entity Framework Core 8                        │
│                                                                   │
│                         ┌─────────────┐                          │
│                         │   SQLite    │                          │
│                         │ or SQL Srv  │                          │
│                         └─────────────┘                          │
└──────────────────────────────────────────────────────────────────┘
```

## Folder Structure (Detailed)

```
InterviewManagement/
├── .gitignore
├── README.md                          # Main project documentation
├── QUICK_START.md                     # Quick setup guide
├── PROJECT_STATUS.md                  # Completion status
├── DEVELOPER_GUIDE.md                 # This file
├── setup.sh                           # Auto setup (Linux/Mac)
├── setup.bat                          # Auto setup (Windows)
│
├── InterviewManagement.Backend/
│   ├── Models/                        # Entity models
│   │   ├── User.cs
│   │   ├── CandidateProfile.cs
│   │   ├── HRProfile.cs
│   │   ├── Company.cs
│   │   ├── JobApplication.cs
│   │   ├── Interview.cs
│   │   ├── InterviewRound.cs
│   │   ├── InterviewQuestion.cs
│   │   ├── OfferDocument.cs
│   │   ├── StatusHistory.cs
│   │   └── AuditLog.cs
│   │
│   ├── DTOs/                          # Data Transfer Objects
│   │   ├── AuthDto.cs
│   │   ├── UserDto.cs (in AuthDto.cs)
│   │   ├── JobApplicationDto.cs
│   │   ├── InterviewDto.cs
│   │   ├── InterviewRoundDto.cs
│   │   ├── InterviewQuestionDto.cs
│   │   ├── CompanyDto.cs
│   │   ├── StatusHistoryDto.cs
│   │   ├── OfferDocumentDto.cs
│   │   ├── CandidateProfileDto.cs
│   │   ├── AuditLogDto.cs
│   │   └── PaginationDto.cs
│   │
│   ├── Controllers/                   # API Endpoints
│   │   ├── AuthController.cs
│   │   ├── UsersController.cs
│   │   ├── JobApplicationsController.cs
│   │   ├── CompaniesController.cs
│   │   ├── InterviewsController.cs
│   │   └── (TODO: Others)
│   │
│   ├── Services/                      # Business Logic
│   │   ├── AuthService.cs
│   │   ├── UserService.cs
│   │   ├── JobApplicationService.cs
│   │   ├── CompanyService.cs
│   │   ├── InterviewService.cs
│   │   └── (TODO: Others)
│   │
│   ├── Repositories/                  # Data Access Layer
│   │   ├── Repository.cs              # Generic repository
│   │   ├── UserRepository.cs
│   │   ├── JobApplicationRepository.cs
│   │   ├── CompanyRepository.cs
│   │   ├── InterviewRepository.cs
│   │   └── AuditLogRepository.cs
│   │
│   ├── Data/
│   │   └── ApplicationDbContext.cs    # EF Core DbContext
│   │
│   ├── Auth/
│   │   ├── JwtTokenService.cs         # JWT token generation
│   │   └── PasswordService.cs         # Password hashing
│   │
│   ├── Middleware/                    # (TODO)
│   │   └── ErrorHandlingMiddleware.cs
│   │
│   ├── Utilities/                     # (TODO)
│   │   └── Helper utilities
│   │
│   ├── Program.cs                     # Application startup
│   ├── appsettings.json              # Configuration
│   ├── appsettings.Development.json  # Dev configuration
│   ├── InterviewManagement.Backend.csproj
│   ├── interview_management.db       # SQLite database (auto-created)
│   └── README.md
│
└── InterviewManagement.Frontend/
    ├── src/
    │   ├── components/
    │   │   ├── ProtectedRoute.jsx    # Route protection
    │   │   └── Layout.jsx             # Main layout with navbar
    │   │
    │   ├── pages/
    │   │   ├── LoginPage.jsx
    │   │   ├── RegisterPage.jsx
    │   │   ├── CandidateDashboard.jsx
    │   │   ├── HRDashboard.jsx
    │   │   ├── AdminDashboard.jsx
    │   │   └── (TODO: Others)
    │   │
    │   ├── services/
    │   │   ├── apiClient.js           # Axios instance
    │   │   ├── authAPI.js             # Auth endpoints
    │   │   ├── jobApplicationAPI.js   # Job app endpoints
    │   │   ├── companyAPI.js          # Company endpoints
    │   │   └── (TODO: Others)
    │   │
    │   ├── context/
    │   │   └── AuthContext.jsx        # Auth state
    │   │
    │   ├── hooks/                     # (TODO)
    │   │   └── useAuth.js (in AuthContext)
    │   │
    │   ├── utils/                     # (TODO)
    │   │   ├── formatting.js
    │   │   ├── validation.js
    │   │   └── constants.js
    │   │
    │   ├── styles/
    │   │   ├── globals.css
    │   │   ├── auth.css
    │   │   ├── layout.css
    │   │   ├── dashboard.css
    │   │   └── (TODO: Others)
    │   │
    │   ├── App.jsx                    # Main app component
    │   └── main.jsx                   # React entry point
    │
    ├── public/
    │   └── (static files)
    │
    ├── index.html                     # HTML entry point
    ├── package.json
    ├── vite.config.js
    ├── tsconfig.json
    ├── .env.example
    ├── .gitignore
    └── README.md
```

## API Endpoints Reference

### Authentication
```
POST   /api/auth/login       - Login (public)
POST   /api/auth/register    - Register (public)
GET    /api/auth/me          - Get current user (protected)
```

### Users
```
GET    /api/users            - Get all users (Admin)
GET    /api/users/{id}       - Get user by ID (anyone)
GET    /api/users/role/{role} - Get users by role (Admin)
POST   /api/users            - Create user (Admin)
PUT    /api/users/{id}       - Update user
DELETE /api/users/{id}       - Delete user (SuperAdmin)
PUT    /api/users/{id}/role  - Change user role (SuperAdmin)
```

### Job Applications
```
GET    /api/jobapplications                    - Get paginated (all params optional)
GET    /api/jobapplications/{id}               - Get by ID
GET    /api/jobapplications/candidate/{id}    - Get candidate's applications
GET    /api/jobapplications/company/{id}      - Get company's applications
POST   /api/jobapplications                    - Create application
PUT    /api/jobapplications/{id}               - Update application
DELETE /api/jobapplications/{id}               - Delete application
```

### Companies
```
GET    /api/companies          - Get all companies
GET    /api/companies/{id}     - Get company by ID
GET    /api/companies/search   - Search companies
POST   /api/companies          - Create company (Admin)
PUT    /api/companies/{id}     - Update company (Admin)
DELETE /api/companies/{id}     - Delete company (SuperAdmin)
```

### Interviews
```
GET    /api/interviews/{id}                      - Get interview
GET    /api/interviews/application/{id}         - Get by application
GET    /api/interviews/interviewer/{id}         - Get by interviewer
POST   /api/interviews                           - Create (HR/Admin)
PUT    /api/interviews/{id}                      - Update (HR/Admin)
DELETE /api/interviews/{id}                      - Delete (HR/Admin)
```

## Database Schema Overview

### Core Tables
- **Users** - System users with roles
- **CandidateProfiles** - Additional candidate info
- **HRProfiles** - Additional HR info
- **Companies** - Company directory
- **JobApplications** - Application tracking

### Interview Flow
- **Interviews** - Interview instances
- **InterviewRounds** - Round breakdown (phone, technical, etc.)
- **InterviewQuestions** - Questions and answers
- **InterviewFeedbacks** - Feedback and ratings

### Support Tables
- **OfferDocuments** - Offer documents
- **StatusHistory** - Application status timeline
- **AuditLogs** - System audit trail

## Development Workflow

### Backend Development

#### Adding a New Entity
1. Create model in `Models/NewEntity.cs`
2. Add DbSet to `ApplicationDbContext.cs`
3. Create DTOs in `DTOs/NewEntityDto.cs`
4. Create repository in `Repositories/NewEntityRepository.cs`
5. Create service in `Services/NewEntityService.cs`
6. Create controller in `Controllers/NewEntityController.cs`
7. Register in `Program.cs` DI

#### Running Migrations
```bash
# Create migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Revert migration
dotnet ef database update PreviousMigrationName

# Remove last migration
dotnet ef migrations remove
```

### Frontend Development

#### Adding a New Page
1. Create component in `src/pages/NewPage.jsx`
2. Create API service in `src/services/newPageAPI.js`
3. Add route in `App.jsx`
4. Create CSS in `src/styles/newpage.css`
5. Import and style as needed

#### Component Conventions
- Use functional components with hooks
- Custom hooks prefixed with `use` (e.g., `useData`)
- Context providers at app level
- Props destructuring
- Memoization where needed

## Environment Configuration

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=interview_management.db"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-minimum-32-characters",
    "Issuer": "InterviewManagementAPI",
    "Audience": "InterviewManagementClient",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Frontend (.env)
```
REACT_APP_API_URL=https://localhost:5001/api
REACT_APP_LOG_LEVEL=info
```

## Common Development Tasks

### Build Backend
```bash
cd InterviewManagement.Backend
dotnet build
dotnet publish -c Release -o publish
```

### Build Frontend
```bash
cd InterviewManagement.Frontend
npm run build
npm run preview
```

### Run Tests
```bash
# Backend
dotnet test

# Frontend
npm test
```

### Debug Backend
```bash
# In VS Code, press F5 or use launch configuration
dotnet run --configuration Debug
```

### Debug Frontend
```bash
# Use browser DevTools (F12)
# React DevTools browser extension recommended
npm run dev
```

## Performance Optimization Tips

### Backend
- Use async/await for I/O operations ✅
- Implement pagination for large datasets
- Add query result caching
- Optimize database queries with .Include()
- Add database indexes ✅

### Frontend
- Lazy load routes with React.lazy()
- Memoize expensive components
- Use useCallback for event handlers
- Implement virtual scrolling for long lists
- Optimize bundle size with code splitting

## Security Best Practices

### Backend
- ✅ Use HTTPS in production
- ✅ Validate all inputs
- ✅ Implement rate limiting
- ✅ Use strong JWT secrets
- ✅ Hash passwords securely
- ✅ Implement CORS properly
- Sanitize user input
- Use parameterized queries (EF Core)
- Implement request size limits

### Frontend
- ✅ Store JWT in httpOnly cookies (recommended)
- Validate form inputs
- Prevent XSS attacks
- Don't store sensitive data in localStorage
- Use CSRF tokens for state-changing requests
- Validate API responses

## Testing Strategy

### Unit Tests
- Service logic
- Helper functions
- Component logic

### Integration Tests
- API endpoints
- Database operations
- Authentication flow

### E2E Tests
- User workflows
- Critical paths
- Error scenarios

## Deployment Checklist

- [ ] Environment variables configured
- [ ] Database migrations applied
- [ ] HTTPS certificates installed
- [ ] JWT secrets changed
- [ ] CORS origins configured
- [ ] Logging set up
- [ ] Error monitoring configured
- [ ] Database backups scheduled
- [ ] Health check endpoints available
- [ ] Rate limiting configured
- [ ] Load testing completed
- [ ] Security audit completed

## Troubleshooting

### Common Issues

#### Port Already in Use
```bash
# Linux/Mac
lsof -i :5001
lsof -i :3000

# Windows
netstat -ano | findstr :5001
netstat -ano | findstr :3000

# Kill process
kill -9 <PID>  # Linux/Mac
taskkill /PID <PID> /F  # Windows
```

#### CORS Issues
Check `Program.cs` cors configuration and ensure frontend origin is whitelisted

#### Database Issues
```bash
# Reset database
dotnet ef database drop
dotnet ef database update
```

#### Package Issues
```bash
# Clear cache and reinstall
dotnet nuget locals all --clear  # Backend
npm cache clean --force           # Frontend
npm install
```

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core)
- [React Documentation](https://react.dev)
- [Vite Documentation](https://vitejs.dev)
- [JWT.io](https://jwt.io)

---

**Last Updated:** 2024
**Version:** 1.0.0
