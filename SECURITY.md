# Configuración de Variables de Entorno - OWASP Compliant

## Desarrollo
Use `appsettings.Development.json` (NO se debe commitear al repositorio).

## Producción
Configure las siguientes variables de entorno en tu servidor/contenedor:

### PostgreSQL Connection String
```
ConnectionStrings__PostgreSQL=postgresql://user:password@host:port/database?sslmode=require&channel_binding=require
```

## Buenas Prácticas Aplicadas:

**OWASP A02:2021 - Cryptographic Failures**
- Credenciales NO en appsettings.json (producción)
- SSL/TLS habilitado (sslmode=require)
- channel_binding=require para prevenir MITM
- Contraseñas almacenadas con hash BCrypt (`BCrypt.Net-Next`), nunca en texto plano
  - Hash al registrar: `BCrypt.Net.BCrypt.HashPassword(contraseña)`

**OWASP A03:2021 - Injection**
- Usar parámetros preparados en Dapper (parámetros `@nombre`, sin concatenar queries)

**OWASP A06:2021 - Vulnerable & Outdated Components**
- Mantener Npgsql y Dapper actualizados

**Secrets Management**
- appsettings.Development.json en .gitignore
- Variables de entorno para producción
