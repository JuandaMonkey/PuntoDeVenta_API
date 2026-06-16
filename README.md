# PV_API

API REST de un sistema de **Punto de Venta (PV)** construida en **ASP.NET Core (.NET 8)**. Expone endpoints para la gestión de **clientes** y **usuarios**, con autenticación basada en **JWT** y control de acceso por **roles**.

## Stack tecnológico

- **ASP.NET Core 8** (Web API, C#)
- **PostgreSQL** (alojado en Neon) — la lógica de datos vive en **funciones almacenadas** (`fun_postcliente`, `fun_registerUsuario`, `fun_login`)
- **Dapper** + **Npgsql** para el acceso a datos
- **BCrypt.Net-Next** para el hash de contraseñas
- **JWT** (`System.IdentityModel.Tokens.Jwt`, `Microsoft.AspNetCore.Authentication.JwtBearer`) para autenticación

## Estructura del proyecto

El proyecto está dividido en capas, cada una en su propio proyecto (`.csproj`):

```
PV/
├── PV_API/             # Capa de presentación (Web API)
│   ├── Controllers/    # Endpoints HTTP (Auth, Cliente, Usuario)
│   ├── Program.cs      # Configuración: DI, JWT, middleware
│   ├── appsettings.json                # Configuración (sin secretos)
│   └── appsettings.Development.json     # Secretos locales (NO se commitea)
│
├── PV_API.Data/        # Capa de acceso a datos
│   ├── Repositories/   # Implementaciones (ClienteRepository, UsuarioRepository, AuthRepository, JWTRepository)
│   └── Interface/      # Contratos (IClienteRepository, IUsuarioRepository, IAuthRepository, IJWTRepository)
│
├── PV_API.DTOs/        # Objetos de transferencia de datos (entrada/salida de la API)
│   ├── Auth/           # LoginDTO
│   ├── Usuario/        # UsuarioCreateDTO, UsuarioCreateClienteDTO, UsuarioDTO, enums Rol y TipoReferencia
│   └── Cliente/        # DTOs de cliente (filtros, creación, etc.)
│
└── PV_API.Model/       # Modelos de dominio que mapean el resultado de la BD (UsuarioModel, ...)
```

### Descripción de cada módulo

- **PV_API (Presentación):** recibe las peticiones HTTP, valida los DTOs y delega en los repositorios. Aquí se configura la inyección de dependencias, la autenticación/validación de JWT y el pipeline de middleware en `Program.cs`.
- **PV_API.Data (Datos):** abre la conexión a PostgreSQL (`PostgreSQLConfiguration`) y ejecuta las funciones almacenadas con Dapper. Contiene:
  - `ClienteRepository` — alta y consulta de clientes (`fun_postcliente`).
  - `UsuarioRepository` — registro de usuarios (`fun_registerUsuario`), con hash BCrypt de la contraseña.
  - `AuthRepository` — login (`fun_login`): valida credenciales con BCrypt y genera el token.
  - `JWTRepository` — genera el JWT con los claims `id` y `rol`.
- **PV_API.DTOs (Contratos):** define la forma de los datos que entran y salen de la API, con validaciones (`DataAnnotations`). Mantiene los modelos de dominio separados del contrato público.
- **PV_API.Model (Dominio):** clases que representan filas/resultados de la base de datos (p. ej. `UsuarioModel`).

## Roles y autenticación

La autenticación es por **JWT**. Al hacer login (`POST /api/auth/login`) se valida la contraseña (hash BCrypt) y se devuelve un token firmado (HS256) que incluye los claims `id` y `rol`, con expiración.

Roles disponibles (`enum Rol`):

| Rol        | Descripción                                  |
|------------|----------------------------------------------|
| `admin`    | Acceso administrativo total                   |
| `empleado` | Operación del punto de venta                   |
| `cliente`  | Acceso de cliente final                        |

Existe además `enum TipoReferencia` (`empleado`, `cliente`) que indica a qué entidad referencia el usuario al registrarse.

Para proteger endpoints se usan los atributos:
```csharp
[Authorize]                      // requiere token válido
[Authorize(Roles = "admin")]     // requiere rol admin
```
El token se envía en la cabecera:
```
Authorization: Bearer <token>
```

## Configuración

Los secretos NO van en `appsettings.json` (que se commitea). Para desarrollo, crea `PV_API/appsettings.Development.json` (incluido en `.gitignore`):

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=<host>.neon.tech;Port=5432;Database=punto_venta;Username=<user>;Password=<password>;SSL Mode=Require;Channel Binding=Require"
  },
  "Jwt": {
    "Key": "clave-secreta-de-al-menos-32-caracteres",
    "Issuer": "PV_API",
    "Audience": "PV_API_Clientes"
  }
}
```

En producción, usa variables de entorno (separador de sección `__`): `ConnectionStrings__PostgreSQL`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`. Ver `security.md` para detalles.

## Cómo correr el proyecto

Requisitos: **.NET 8 SDK** y acceso a la base de datos PostgreSQL.

1. Configura `appsettings.Development.json` (sección anterior).
2. Restaura dependencias y compila:
   ```
   cd PV_API
   dotnet restore
   dotnet build
   ```
3. Ejecuta la API:
   ```
   dotnet run
   ```
   La consola mostrará la URL (p. ej. `http://localhost:5xxx`). Si Swagger está habilitado, la documentación interactiva estará en `/swagger`.

## Endpoints principales

| Método | Ruta                  | Descripción                          |
|--------|-----------------------|--------------------------------------|
| POST   | `/api/auth/login`     | Login; devuelve un JWT               |
| POST   | `/api/usuario`        | Registro de usuario                  |
| POST   | `/api/cliente`        | Alta de cliente                      |

(Ajusta esta tabla según las rutas reales de tus controladores.)

## Notas

- Las contraseñas se almacenan **hasheadas con BCrypt**, nunca en texto plano.
- El acceso a datos usa **parámetros** de Dapper (sin concatenar SQL) y **funciones almacenadas** de PostgreSQL.
- Consulta `security.md` para las prácticas de seguridad aplicadas (OWASP).
