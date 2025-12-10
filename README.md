# TalentoPlus Employee Management System

## About the Project

TalentoPlus is a comprehensive Employee Management System built with ASP.NET Core, following Clean Architecture principles. The system consists of:

- **Web Application**: Administrative panel for HR management
- **REST API**: Employee self-service with JWT authentication
- **PostgreSQL Database**: Data persistence
- **Docker**: Complete containerization

## Features

### Web Application (HR Admin)
- ✅ Employee CRUD operations
- ✅ Excel import/export
- ✅ PDF resume generation
- ✅ AI-powered dashboard with natural language queries
- ✅ ASP.NET Core Identity authentication

### REST API (Employee Self-Service)
- ✅ Employee self-registration with email notification
- ✅ JWT authentication
- ✅ View personal information
- ✅ Download personal resume (PDF)
- ✅ Swagger documentation

## Technology Stack

- **Backend**: ASP.NET Core 8.0
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core
- **Architecture**: Clean Architecture with CQRS (MediatR)
- **Authentication**: 
  - Web: ASP.NET Core Identity
  - API: JWT Bearer tokens
- **PDF Generation**: QuestPDF
- **Excel Processing**: EPPlus
- **AI Integration**: Google Gemini API
- **Password Hashing**: BCrypt.Net
- **Containerization**: Docker & Docker Compose

## Prerequisites

- Docker and Docker Compose
- .NET 8 SDK (for local development)
- PostgreSQL (if running locally without Docker)

## Quick Start with Docker

### 1. Clone the Repository

```bash
git clone <repository-url>
cd TalentoPlus
```

### 2. Configure Environment Variables

Create a `.env` file in the root directory:

```env
# SMTP Configuration (for sending emails)
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=your-email@gmail.com
SMTP_PASSWORD=your-app-password
SMTP_FROM=noreply@talentoplus.com

# Gemini AI API Key (for dashboard AI features)
GEMINI_API_KEY=your-gemini-api-key-here
```

**Important**: 
- For Gmail, use an [App Password](https://support.google.com/accounts/answer/185833)
- Get a Gemini API key from [Google AI Studio](https://aistudio.google.com/app/apikey)

### 3. Run with Docker Compose

```bash
docker-compose up --build
```

This will:
- Start PostgreSQL database
- Build and run the Web application
- Build and run the API
- Apply database migrations automatically
- Seed initial departments and admin user

### 4. Access the Applications

- **Web Application**: http://localhost:5000
- **API**: http://localhost:5001
- **Swagger UI**: http://localhost:5001/swagger

## Default Credentials

### Admin Panel (Web Application)
- **Email**: `admin@talentoplus.com`
- **Password**: `Admin123!`

## Running Locally (Without Docker)

### 1. Setup PostgreSQL

Create a database named `talentoplus`

### 2. Update Connection String

In `src/TalentoPlus.Web/appsettings.json` and `src/TalentoPlus.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=talentoplus;Username=postgres;Password=yourpassword"
}
```

### 3. Apply Migrations

```bash
cd src/TalentoPlus.Web
dotnet ef database update
```

### 4. Run Applications

Terminal 1 (Web):
```bash
cd src/TalentoPlus.Web
dotnet run
```

Terminal 2 (API):
```bash
cd src/TalentoPlus.Api
dotnet run
```

## Running Tests

### Unit Tests
```bash
dotnet test tests/TalentoPlus.Tests.Unit/TalentoPlus.Tests.Unit.csproj
```

### Integration Tests
```bash
dotnet test tests/TalentoPlus.Tests.Integration/TalentoPlus.Tests.Integration.csproj
```

### All Tests
```bash
dotnet test
```

## Project Structure

```
TalentoPlus/
├── src/
│   ├── TalentoPlus.Domain/         # Domain entities, enums, value objects, interfaces
│   ├── TalentoPlus.Application/    # CQRS commands/queries, DTOs, business logic
│   ├── TalentoPlus.Infrastructure/ # EF Core, repositories, external services
│   ├── TalentoPlus.Web/            # MVC admin web application
│   └── TalentoPlus.Api/            # REST API for employees
├── tests/
│   ├── TalentoPlus.Tests.Unit/
│   └── TalentoPlus.Tests.Integration/
├── docs/
│   └── SampleEmployees.xlsx        # Sample Excel file for import
├── compose.yaml                     # Docker Compose configuration
└── README.md
```

## Using the System

### Web Application

1. **Login**: Navigate to http://localhost:5000 and login with admin credentials
2. **Dashboard**: View employee statistics and use AI chat for queries like:
   - "¿Cuántos empleados están en vacaciones?"
   - "¿Cuántos empleados hay en el departamento de Tecnología?"
3. **Employees**: Create, edit, delete employees
4. **Import Excel**: Upload the sample Excel file from `docs/SampleEmployees.xlsx`
5. **Generate PDF**: Click on any employee to download their resume

### REST API

#### 1. List Departments (Public)
```bash
curl http://localhost:5001/api/department
```

#### 2. Register Employee (Public)
```bash
curl -X POST http://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "documentNumber": "1234567890",
    "firstName": "Juan",
    "lastName": "Pérez",
    "email": "juan.perez@example.com",
    "phone": "+57 300 1234567",
    "address": "Calle 123 #45-67",
    "birthDate": "1990-01-15",
    "position": "Desarrollador",
    "departmentId": 5,
    "professionalProfile": "Desarrollador con experiencia en .NET",
    "password": "SecurePassword123"
  }'
```

**Note**: A welcome email will be sent to the provided email address.

#### 3. Login (Public)
```bash
curl -X POST http://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "documentNumber": "1234567890",
    "email": "juan.perez@example.com",
    "password": "SecurePassword123"
  }'
```

Response includes JWT token.

#### 4. Get My Info (Protected)
```bash
curl http://localhost:5001/api/employeeapi/me \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

#### 5. Download My Resume (Protected)
```bash
curl http://localhost:5001/api/employeeapi/resume \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  --output resume.pdf
```

## Excel Import Format

The Excel file should have the following columns:
1. Document Number
2. First Name
3. Last Name
4. Birth Date
5. Address
6. Phone
7. Email
8. Position
9. Salary
10. Hiring Date
11. Status (Activo/Inactivo/Vacaciones)
12. Education Level
13. Professional Profile
14. Department

See `docs/SampleEmployees.xlsx` for a complete example.

## Troubleshooting

### Database Connection Issues
- Ensure PostgreSQL is running
- Check connection string in appsettings.json
- Verify PostgreSQL accepts connections from Docker containers

### Email Sending Fails
- Check SMTP credentials
- For Gmail, ensure "Less secure app access" is enabled or use an App Password
- Check firewall/network settings

### AI Queries Not Working
- Verify Gemini API key is configured correctly
- Check API key permissions in Google AI Studio
- Review logs for specific error messages

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Autor
**Jorge Henriquez**

## 🔗 Repositorio
[https://github.com/jorgea-hn/TalentoPlus.git](https://github.com/jorgea-hn/TalentoPlus.git)

## Support

For issues or questions, please open an issue in the repository.

---

**Developed with ❤️ using Clean Architecture and ASP.NET Core**