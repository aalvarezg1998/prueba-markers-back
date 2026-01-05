# 🏦 Sistema de Gestión de Préstamos Bancarios

Sistema completo de gestión de préstamos con **Arquitectura Hexagonal** en Backend (.NET 6) y Frontend (React).

## 📋 Tabla de Contenidos

- [Características](#características)
- [Arquitectura](#arquitectura)
- [Tecnologías](#tecnologías)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Instalación](#instalación)
- [Configuración](#configuración)
- [Ejecución](#ejecución)
- [Testing](#testing)
- [API Documentation](#api-documentation)
- [Diagramas](#diagramas)

## ✨ Características

### Funcionalidades de Usuario
- ✅ Registro y autenticación con JWT
- ✅ Solicitud de préstamos
- ✅ Consulta de préstamos propios
- ✅ Visualización de estado de préstamos

### Funcionalidades de Administrador
- ✅ Aprobación de préstamos
- ✅ Rechazo de préstamos
- ✅ Visualización de todas las solicitudes
- ✅ Dashboard administrativo

### Características Técnicas
- 🏗️ Arquitectura Hexagonal (Ports & Adapters)
- 🔐 Autenticación JWT con Roles
- 💾 PostgreSQL con EF Core
- ⚡ Cache en memoria
- 🧪 Tests unitarios completos
- 📝 Validaciones robustas
- 🎨 UI moderna y responsiva

## 🏛️ Arquitectura

### Backend - Arquitectura Hexagonal

```
┌─────────────────────────────────────────────────────────┐
│                     API Layer                           │
│              (Driving Adapters)                         │
│  Controllers, Middleware, DI Configuration              │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│                Application Layer                        │
│                  (Use Cases)                            │
│  RequestLoan, ApproveLoan, RejectLoan, GetLoans        │
│  Input Ports, Output Ports (Interfaces)                │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│                  Domain Layer                           │
│              (Business Logic)                           │
│  Entities: User, Loan                                   │
│  Enums: LoanStatus, UserRole                           │
│  Business Rules (Pure Domain Logic)                     │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│              Infrastructure Layer                       │
│               (Driven Adapters)                         │
│  EF Core, PostgreSQL, JWT, Cache, Repositories         │
└─────────────────────────────────────────────────────────┘
```

### Frontend - Arquitectura Hexagonal

```
┌─────────────────────────────────────────────────────────┐
│                      UI Layer                           │
│              (Driving Adapters)                         │
│  React Components, Routes, Forms                        │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│                Application Layer                        │
│                  (Use Cases)                            │
│  requestLoan, getMyLoans, approveLoan, rejectLoan      │
│  Ports: AuthPort, LoanPort                             │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│                  Domain Layer                           │
│              (Business Models)                          │
│  Models: Loan, User                                     │
│  Enums: LoanStatus, UserRole                           │
│  Validations                                            │
└─────────────────┬───────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────────┐
│              Infrastructure Layer                       │
│               (Driven Adapters)                         │
│  HTTP Client (Axios), JWT Handler, LocalStorage        │
└─────────────────────────────────────────────────────────┘
```

## 🛠️ Tecnologías

### Backend
- **.NET 6** - Framework principal
- **ASP.NET Core Web API** - API REST
- **Entity Framework Core 6** - ORM
- **PostgreSQL** - Base de datos
- **JWT Bearer** - Autenticación
- **xUnit** - Testing framework
- **Moq** - Mocking library
- **FluentValidation** - Validaciones
- **AutoMapper** - Mapeo de objetos

### Frontend
- **React 18** - UI Library
- **TypeScript** - Type safety
- **Vite** - Build tool
- **React Router** - Routing
- **Axios** - HTTP client
- **React Hook Form** - Form management
- **Material-UI (MUI)** - Component library
- **Jest** - Testing framework
- **React Testing Library** - Component testing

## 📁 Estructura del Proyecto

```
Prurba_markers/
├── backend/
│   ├── LoanSystem.sln
│   ├── src/
│   │   ├── LoanSystem.Domain/           # Core/Domain Layer
│   │   │   ├── Entities/
│   │   │   │   ├── User.cs
│   │   │   │   └── Loan.cs
│   │   │   ├── Enums/
│   │   │   │   ├── LoanStatus.cs
│   │   │   │   └── UserRole.cs
│   │   │   └── Exceptions/
│   │   │       └── DomainException.cs
│   │   │
│   │   ├── LoanSystem.Application/      # Application Layer
│   │   │   ├── DTOs/
│   │   │   ├── UseCases/
│   │   │   │   ├── RequestLoanUseCase.cs
│   │   │   │   ├── ApproveLoanUseCase.cs
│   │   │   │   ├── RejectLoanUseCase.cs
│   │   │   │   └── GetUserLoansUseCase.cs
│   │   │   ├── Ports/
│   │   │   │   ├── Input/
│   │   │   │   └── Output/
│   │   │   └── Validators/
│   │   │
│   │   ├── LoanSystem.Infrastructure/   # Infrastructure Layer
│   │   │   ├── Persistence/
│   │   │   │   ├── LoanDbContext.cs
│   │   │   │   ├── Repositories/
│   │   │   │   └── Migrations/
│   │   │   ├── Security/
│   │   │   │   └── JwtTokenService.cs
│   │   │   └── Cache/
│   │   │       └── CacheService.cs
│   │   │
│   │   └── LoanSystem.API/              # API Layer
│   │       ├── Controllers/
│   │       ├── Middleware/
│   │       ├── Filters/
│   │       ├── Program.cs
│   │       └── appsettings.json
│   │
│   └── tests/
│       ├── LoanSystem.Domain.Tests/
│       ├── LoanSystem.Application.Tests/
│       └── LoanSystem.Infrastructure.Tests/
│
├── frontend/
│   ├── src/
│   │   ├── domain/                      # Domain Layer
│   │   │   ├── models/
│   │   │   ├── enums/
│   │   │   └── validators/
│   │   │
│   │   ├── application/                 # Application Layer
│   │   │   ├── useCases/
│   │   │   ├── ports/
│   │   │   └── context/
│   │   │
│   │   ├── infrastructure/              # Infrastructure Layer
│   │   │   ├── adapters/
│   │   │   ├── http/
│   │   │   └── storage/
│   │   │
│   │   └── ui/                          # UI Layer
│   │       ├── components/
│   │       ├── pages/
│   │       ├── routes/
│   │       └── App.tsx
│   │
│   ├── tests/
│   ├── package.json
│   └── vite.config.ts
│
├── docs/
│   ├── architecture/
│   │   ├── backend-architecture.md
│   │   ├── frontend-architecture.md
│   │   └── diagrams/
│   ├── api/
│   │   └── endpoints.md
│   └── setup/
│       └── database-setup.md
│
└── README.md
```

## 🚀 Instalación

### Prerrequisitos

- **.NET 6 SDK** - [Descargar](https://dotnet.microsoft.com/download/dotnet/6.0)
- **Node.js 18+** - [Descargar](https://nodejs.org/)
- **PostgreSQL 14+** - [Descargar](https://www.postgresql.org/download/)
- **Git** - [Descargar](https://git-scm.com/)

### Clonar el Repositorio

```bash
git clone <repository-url>
cd Prurba_markers
```

### Backend Setup

```bash
cd backend

# Restaurar paquetes NuGet
dotnet restore

# Crear base de datos
dotnet ef database update --project src/LoanSystem.Infrastructure --startup-project src/LoanSystem.API

# Ejecutar tests
dotnet test

# Ejecutar aplicación
cd src/LoanSystem.API
dotnet run
```

La API estará disponible en: `https://localhost:7001`

### Frontend Setup

```bash
cd frontend

# Instalar dependencias
npm install

# Ejecutar en modo desarrollo
npm run dev

# Ejecutar tests
npm test

# Build para producción
npm run build
```

La aplicación estará disponible en: `http://localhost:5173`

## ⚙️ Configuración

### Backend - appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=LoanSystemDB;Username=postgres;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-min-32-characters-long",
    "Issuer": "LoanSystemAPI",
    "Audience": "LoanSystemClient",
    "ExpirationMinutes": 60
  },
  "CacheSettings": {
    "DefaultExpirationMinutes": 10
  }
}
```

### Frontend - .env

```env
VITE_API_BASE_URL=https://localhost:7001/api
VITE_APP_NAME=Loan Management System
```

## 🎮 Ejecución

### Usuarios de Prueba

#### Administrador
- **Email**: admin@loansystem.com
- **Password**: Admin123!

#### Usuario Regular
- **Email**: user@loansystem.com
- **Password**: User123!

### Flujo de Trabajo

1. **Registro/Login** - Autenticarse en el sistema
2. **Solicitar Préstamo** (Usuario) - Completar formulario de solicitud
3. **Ver Mis Préstamos** (Usuario) - Consultar estado
4. **Aprobar/Rechazar** (Admin) - Gestionar solicitudes
5. **Dashboard** (Admin) - Vista general del sistema

## 🧪 Testing

### Backend Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar con cobertura
dotnet test /p:CollectCoverage=true /p:CoverageReporter=html

# Ejecutar tests específicos
dotnet test --filter "FullyQualifiedName~RequestLoanUseCase"
```

### Frontend Tests

```bash
# Ejecutar todos los tests
npm test

# Ejecutar con cobertura
npm run test:coverage

# Ejecutar en modo watch
npm run test:watch
```

## 📚 API Documentation

### Endpoints Principales

#### Authentication
- `POST /api/auth/register` - Registrar usuario
- `POST /api/auth/login` - Iniciar sesión

#### Loans (User)
- `POST /api/loans` - Solicitar préstamo
- `GET /api/loans/my-loans` - Obtener mis préstamos

#### Loans (Admin)
- `GET /api/loans` - Obtener todos los préstamos
- `PUT /api/loans/{id}/approve` - Aprobar préstamo
- `PUT /api/loans/{id}/reject` - Rechazar préstamo

Ver documentación completa en: [docs/api/endpoints.md](docs/api/endpoints.md)

## 📊 Diagramas

### Diagrama de Casos de Uso

```
┌─────────────┐
│   Usuario   │
└──────┬──────┘
       │
       ├─── Registrarse
       ├─── Iniciar Sesión
       ├─── Solicitar Préstamo
       └─── Ver Mis Préstamos

┌─────────────┐
│    Admin    │
└──────┬──────┘
       │
       ├─── Ver Todas las Solicitudes
       ├─── Aprobar Préstamo
       └─── Rechazar Préstamo
```

### Diagrama de Flujo de Datos

```
Frontend (React)
    │
    ├─── HTTP Request (JWT Token)
    │
    ▼
API Controllers
    │
    ├─── Validación & Autorización
    │
    ▼
Use Cases (Application)
    │
    ├─── Business Logic
    │
    ▼
Repositories (Infrastructure)
    │
    ├─── EF Core
    │
    ▼
PostgreSQL Database
```

## 🔐 Seguridad

- ✅ Autenticación JWT
- ✅ Autorización basada en roles
- ✅ Validación de entrada
- ✅ Protección CORS
- ✅ HTTPS obligatorio
- ✅ Sanitización de datos

## 🤝 Contribución

1. Fork el proyecto
2. Crea una rama feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto está bajo la Licencia MIT.

## 👥 Autores

- **Arquitecto Senior** - Diseño de Arquitectura Hexagonal
- **Desarrollador Full-Stack** - Implementación Backend & Frontend

## 🙏 Agradecimientos

- Arquitectura Hexagonal inspirada en Alistair Cockburn
- Clean Architecture de Robert C. Martin
- Domain-Driven Design de Eric Evans

---

**Nota**: Este es un proyecto educativo que demuestra la implementación profesional de Arquitectura Hexagonal en aplicaciones modernas.
# prueba-markers-back
