# Seguridad - PV_API (OWASP Compliant)

Guía de seguridad de la API, según lo implementado en el proyecto. Stack: ASP.NET Core (.NET 8), PostgreSQL (Neon), Dapper, Npgsql.

## Configuración de Variables de Entorno

### Desarrollo
- Usar `appsettings.Development.json` (en `.gitignore`, NO se commitea) o `dotnet user-secrets` para los secretos.
- `appsettings.json` (commiteado) contiene solo la estructura, sin valores secretos.

### Producción (Render / contenedor)
Configurar como variables de entorno (separador de sección = doble guion bajo `__`):
```
ConnectionStrings__PostgreSQL=Host=...neon.tech;Port=5432;Database=punto_venta;Username=...;Password=...;SSL Mode=Require;Channel Binding=Require
Jwt__Key=clave-secreta-de-al-menos-32-caracteres
Jwt__Issuer=PV_API
Jwt__Audience=PV_API_Clientes
ASPNETCORE_ENVIRONMENT=Production
```
Las variables de entorno sobreescriben a `appsettings.json` en producción.

---

## Buenas Prácticas Aplicadas

### OWASP A01:2021 - Broken Access Control
- Autorización por roles (admin, empleado, cliente) mediante JWT.
- Proteger endpoints con `[Authorize]` y, donde aplique, `[Authorize(Roles = "admin")]`.

### OWASP A02:2021 - Cryptographic Failures
- Credenciales y secretos NO en `appsettings.json` (producción) — se usan variables de entorno / `appsettings.Development.json` (gitignored).
- SSL/TLS habilitado en la conexión a la BD (`SSL Mode=Require`).
- `Channel Binding=Require` para prevenir MITM.
- Contraseñas almacenadas con hash **BCrypt** (`BCrypt.Net-Next`), nunca en texto plano:
  - Registro: `BCrypt.Net.BCrypt.HashPassword(contraseña)`
  - Login: `BCrypt.Net.BCrypt.Verify(contraseña, hash)`
- Clave JWT (`Jwt:Key`) tratada como secreto, en variables de entorno, mínimo 32 caracteres (HS256).

### OWASP A03:2021 - Injection
- Parámetros preparados en Dapper (`@nombre`), sin concatenar queries.
- Acceso a datos vía funciones almacenadas de PostgreSQL.

### OWASP A07:2021 - Identification and Authentication Failures
- Autenticación con **JWT** (HS256) que incluye `id` y `rol`; token con expiración (2 h).
- Validación del token en la API (`ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, `ValidateIssuerSigningKey`).
- En el login se devuelve un **mensaje genérico** ("Usuario o contraseña incorrectos") para no permitir enumeración de usuarios.

### OWASP A06:2021 - Vulnerable & Outdated Components
- Mantener actualizados Npgsql, Dapper y los paquetes de JWT.
- Versiones de paquetes alineadas al target framework (net8.0).

---

## Gestión de Secretos
- `appsettings.Development.json` en `.gitignore`.
- Secretos en variables de entorno (producción) o `dotnet user-secrets` (desarrollo).
- Si un secreto se expone, **rotarlo** (regenerar contraseña de BD y clave JWT).
