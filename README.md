# Million Real Estate

API RESTful para la gestión de propiedades inmobiliarias desarrollada con .NET 9 y MongoDB.

**Nota:** La aplicación incluye un seeder que genera datos de muestra automáticamente al iniciar por primera vez. Esto permite probar los endpoints con propiedades y propietarios de ejemplo sin necesidad de crear datos manualmente.

## Tabla de Contenidos

- [Requisitos Previos](#requisitos-previos)
- [Tecnologías y Versiones](#tecnologías-y-versiones)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Configuración Inicial](#configuración-inicial)
- [Instalación y Ejecución](#instalación-y-ejecución)
- [Configuración de MongoDB](#configuración-de-mongodb)
- [Endpoints Disponibles](#endpoints-disponibles)
- [Ejecutar Tests](#ejecutar-tests)

## Requisitos Previos

Antes de comenzar, asegúrate de tener instalado lo siguiente:

- **.NET SDK 9.0** o superior - [Descargar](https://dotnet.microsoft.com/download/dotnet/9.0)
- **MongoDB 6.0** o superior - [Descargar](https://www.mongodb.com/try/download/community)

## Tecnologías y Versiones

### Framework y Runtime
- **.NET 9.0** (`net9.0`)
- ASP.NET Core 9.0

### Base de Datos
- **MongoDB** versión 6.0 o superior
- **MongoDB.Driver** versión 3.5.0

### Paquetes NuGet Principales

| Paquete | Versión | Propósito |
|---------|---------|-----------|
| Microsoft.AspNetCore.OpenApi | 9.0.9 | Documentación OpenAPI |
| MongoDB.Driver | 3.5.0 | Conexión con MongoDB |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | Mapeo de objetos |
| Microsoft.Extensions.Configuration.Abstractions | 9.0.9 | Configuración |

## Estructura del Proyecto

El proyecto sigue una arquitectura en capas (Clean Architecture):

```
million-realestate/
├── src/
│   ├── Million.RealEstate.Domain/          # Entidades y lógica de dominio
│   ├── Million.RealEstate.Application/     # Casos de uso y DTOs
│   ├── Million.RealEstate.Infrastructure/  # Repositorios y acceso a datos
│   └── Million.RealEstate.WebApi/          # API REST y endpoints
├── tests/
│   └── Million.RealEstate.Tests/           # Pruebas unitarias
└── Million.RealEstate.sln                  # Solución .NET
```

## Configuración Inicial

### 1. Clonar el Repositorio

```bash
git clone <url-del-repositorio>
cd million-realestate
```

### 2. Verificar Instalación de .NET

```bash
dotnet --version
```

Deberías ver una versión 9.0.x. Si no tienes .NET 9, descárgalo desde [aquí](https://dotnet.microsoft.com/download/dotnet/9.0).

### 3. Restaurar Dependencias

```bash
dotnet restore
```

## Configuración de MongoDB

### 1. Instalar MongoDB

**En Ubuntu/Debian:**
```bash
# Importar clave GPG pública
wget -qO - https://www.mongodb.org/static/pgp/server-6.0.asc | sudo apt-key add -

# Agregar repositorio
echo "deb [ arch=amd64,arm64 ] https://repo.mongodb.org/apt/ubuntu focal/mongodb-org/6.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-6.0.list

# Actualizar e instalar
sudo apt-get update
sudo apt-get install -y mongodb-org

# Iniciar servicio
sudo systemctl start mongod
sudo systemctl enable mongod
```

**En Windows:**
- Descarga el instalador desde [MongoDB Downloads](https://www.mongodb.com/try/download/community)
- Ejecuta el instalador y sigue las instrucciones
- MongoDB se ejecutará como servicio automáticamente

**En macOS:**
```bash
brew tap mongodb/brew
brew install mongodb-community@6.0
brew services start mongodb-community@6.0
```

### 2. Verificar que MongoDB esté Ejecutándose

```bash
mongosh
```

Si se conecta correctamente, MongoDB está funcionando. Sal con `exit`.

### 3. Configurar la Conexión en la Aplicación

El proyecto ya está configurado para conectarse a MongoDB localmente. Revisa los archivos de configuración:

**`src/Million.RealEstate.WebApi/appsettings.json`:**
```json
{
  "MongoDb": {
    "ConnectionString": "mongodb://localhost:27017",
    "Database": "million_realestate"
  },
  "Pagination": {
    "DefaultPageSize": 12,
    "MaxPageSize": 100
  }
}
```

**Si necesitas usar credenciales o un servidor remoto**, modifica el `ConnectionString`:
```json
"ConnectionString": "mongodb://usuario:contraseña@localhost:27017"
```

### 4. Crear la Base de Datos (Opcional)

MongoDB creará automáticamente la base de datos `million_realestate` cuando ejecutes la aplicación por primera vez. También puedes crearla manualmente:

```bash
mongosh
use million_realestate
```

## Instalación y Ejecución

### Opción 1: Ejecutar con .NET CLI

1. **Navega a la carpeta de la API:**
   ```bash
   cd src/Million.RealEstate.WebApi
   ```

2. **Ejecuta la aplicación:**
   ```bash
   dotnet run
   ```

3. **Accede a la aplicación:**
   - API: `http://localhost:5133` o `https://localhost:7197`

### Opción 2: Compilar y Ejecutar en Producción

```bash
# Compilar la solución completa
dotnet build --configuration Release

# Publicar la aplicación
dotnet publish src/Million.RealEstate.WebApi/Million.RealEstate.WebApi.csproj -c Release -o ./publish

# Ejecutar
dotnet ./publish/Million.RealEstate.WebApi.dll
```

## Endpoints Disponibles

### Principales Endpoints

#### Propiedades (Properties)

```
GET    /api/properties           # Listar propiedades (paginado)
GET    /api/properties/{id}      # Obtener propiedad por ID
POST   /api/properties           # Crear nueva propiedad
PUT    /api/properties/{id}      # Actualizar propiedad
DELETE /api/properties/{id}      # Eliminar propiedad
PATCH  /api/properties/{id}/price # Actualizar precio
```

#### Propietarios (Owners)

```
GET    /api/owners               # Listar propietarios
GET    /api/owners/{id}          # Obtener propietario por ID
POST   /api/owners               # Crear nuevo propietario
PUT    /api/owners/{id}          # Actualizar propietario
DELETE /api/owners/{id}          # Eliminar propietario
```

### Paginación

Los endpoints que retornan listas soportan paginación:

```
GET /api/properties?PageNumber=1&PageSize=10
```

**Parámetros:**
- `PageNumber`: Número de página (por defecto: 1)
- `PageSize`: Tamaño de página (por defecto: 12, máximo: 100)

## Ejecutar Tests

### Ejecutar Todos los Tests

```bash
dotnet test
```

### Ejecutar Tests con Cobertura

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Ejecutar Tests de un Proyecto Específico

```bash
dotnet test tests/Million.RealEstate.Tests/Million.RealEstate.Tests.csproj
```

## Variables de Entorno (Opcional)

Puedes sobrescribir la configuración usando variables de entorno:

```bash
export MongoDb__ConnectionString="mongodb://localhost:27017"
export MongoDb__Database="million_realestate"
export Pagination__DefaultPageSize=12
export Pagination__MaxPageSize=100
```

## Solución de Problemas

### Error: "No se puede conectar a MongoDB"

1. Verifica que MongoDB esté ejecutándose:
   ```bash
   sudo systemctl status mongod
   ```

2. Verifica la conexión:
   ```bash
   mongosh
   ```

3. Revisa el `ConnectionString` en `appsettings.json`

### Error: "SDK version not found"

Asegúrate de tener instalado .NET 9.0 SDK:
```bash
dotnet --list-sdks
```

Si no aparece 9.0.x, descárgalo desde [aquí](https://dotnet.microsoft.com/download/dotnet/9.0).

### Puerto ya en uso

Si el puerto 5133 o 7197 está ocupado, puedes cambiar el puerto en `launchSettings.json` o usar:
```bash
dotnet run --urls "http://localhost:5555"
```

## Contribuir

1. Haz fork del repositorio
2. Crea una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`)
3. Realiza tus cambios y haz commit (`git commit -am 'Agregar nueva funcionalidad'`)
4. Sube los cambios (`git push origin feature/nueva-funcionalidad`)
5. Crea un Pull Request

## Licencia

Este proyecto es privado y de uso interno.