# 🔧 Guía de Instalación y Configuración

## ⚠️ Requisitos Previos IMPORTANTES

### .NET SDK

Este proyecto requiere **.NET 6 SDK**. Actualmente tienes instalado .NET 10 SDK.

**Opciones:**

#### Opción 1: Instalar .NET 6 SDK (Recomendado)
1. Descarga .NET 6 SDK desde: https://dotnet.microsoft.com/download/dotnet/6.0
2. Instala el SDK
3. Verifica la instalación: `dotnet --list-sdks`
4. Deberías ver algo como: `6.0.xxx [C:\Program Files\dotnet\sdk]`

#### Opción 2: Actualizar el Proyecto a .NET 8 (Alternativa)
Si prefieres usar una versión más reciente compatible con tu SDK actual:
1. Cambia `<TargetFramework>net6.0</TargetFramework>` a `<TargetFramework>net8.0</TargetFramework>` en todos los archivos `.csproj`
2. Actualiza las versiones de paquetes NuGet a versiones 8.x

### PostgreSQL

1. **Descargar e Instalar PostgreSQL 14+**
   - Windows: https://www.postgresql.org/download/windows/
   - Durante la instalación, anota el usuario y contraseña (por defecto: `postgres`/`postgres`)

2. **Crear la Base de Datos**
   ```sql
   CREATE DATABASE LoanSystemDB;
   ```

3. **Actualizar Connection String**
   - Edita `src/LoanSystem.API/appsettings.json`
   - Actualiza la cadena de conexión con tus credenciales:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=LoanSystemDB;Username=postgres;Password=TU_CONTRASEÑA"
   }
   ```

### Node.js (para el Frontend)

1. **Descargar e Instalar Node.js 18+**
   - https://nodejs.org/
   - Verifica: `node --version` (debe ser v18.x o superior)

## 📦 Instalación del Backend

### 1. Restaurar Paquetes NuGet

```bash
cd backend
dotnet restore
```

### 2. Aplicar Migraciones de Base de Datos

```bash
# Crear la migración inicial
dotnet ef migrations add InitialCreate --project src/LoanSystem.Infrastructure --startup-project src/LoanSystem.API

# Aplicar la migración
dotnet ef database update --project src/LoanSystem.Infrastructure --startup-project src/LoanSystem.API
```

### 3. Compilar el Proyecto

```bash
dotnet build
```

### 4. Ejecutar la API

```bash
cd src/LoanSystem.API
dotnet run
```

La API estará disponible en: **https://localhost:7001**
Swagger UI: **https://localhost:7001** (en desarrollo)

## 🎨 Instalación del Frontend

### 1. Instalar Dependencias

```bash
cd frontend
npm install
```

### 2. Configurar Variables de Entorno

Crea un archivo `.env` en la carpeta `frontend`:

```env
VITE_API_BASE_URL=https://localhost:7001/api
VITE_APP_NAME=Loan Management System
```

### 3. Ejecutar en Modo Desarrollo

```bash
npm run dev
```

La aplicación estará disponible en: **http://localhost:5173**

### 4. Build para Producción

```bash
npm run build
```

## 🧪 Ejecutar Tests

### Backend

```bash
# Todos los tests
dotnet test

# Con cobertura
dotnet test /p:CollectCoverage=true
```

### Frontend

```bash
cd frontend

# Todos los tests
npm test

# Con cobertura
npm run test:coverage

# Modo watch
npm run test:watch
```

## 🔐 Configuración de JWT

El secreto JWT está en `appsettings.json`. **IMPORTANTE**: Cambia este valor en producción:

```json
"JwtSettings": {
  "SecretKey": "CAMBIA-ESTE-SECRETO-EN-PRODUCCION-DEBE-SER-MUY-LARGO-Y-SEGURO",
  "Issuer": "LoanSystemAPI",
  "Audience": "LoanSystemClient",
  "ExpirationMinutes": 60
}
```

## 👥 Usuarios de Prueba

Después de aplicar las migraciones, tendrás estos usuarios:

### Administrador
- **Email**: admin@loansystem.com
- **Password**: Admin123!

### Usuario Regular
- **Email**: user@loansystem.com
- **Password**: User123!

**Nota**: Las contraseñas se establecerán correctamente cuando se apliquen las migraciones.

## 🐛 Solución de Problemas

### Error: "Cannot connect to PostgreSQL"
- Verifica que PostgreSQL esté corriendo
- Verifica las credenciales en `appsettings.json`
- Verifica que la base de datos `LoanSystemDB` exista

### Error: "JWT token invalid"
- Verifica que el `SecretKey` en `appsettings.json` tenga al menos 32 caracteres
- Verifica que el token no haya expirado

### Error: "CORS policy"
- Verifica que el frontend esté corriendo en `http://localhost:5173`
- Si usas otro puerto, actualiza la política CORS en `Program.cs`

### Error: "Migration already applied"
```bash
# Revertir la última migración
dotnet ef database update 0 --project src/LoanSystem.Infrastructure --startup-project src/LoanSystem.API

# Eliminar la migración
dotnet ef migrations remove --project src/LoanSystem.Infrastructure --startup-project src/LoanSystem.API
```

## 📚 Recursos Adicionales

- [Documentación de .NET 6](https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-6)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [React Documentation](https://react.dev/)
- [Vite Documentation](https://vitejs.dev/)
- [Material-UI](https://mui.com/)

## 🚀 Próximos Pasos

1. ✅ Instalar .NET 6 SDK
2. ✅ Instalar PostgreSQL
3. ✅ Configurar la base de datos
4. ✅ Aplicar migraciones
5. ✅ Ejecutar el backend
6. ✅ Instalar dependencias del frontend
7. ✅ Ejecutar el frontend
8. ✅ Probar la aplicación con los usuarios de prueba

---

**¿Necesitas ayuda?** Consulta la documentación en la carpeta `docs/` o revisa los logs de la aplicación.
