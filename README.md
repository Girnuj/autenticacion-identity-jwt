# Autenticación con Identity y JWT

Este proyecto es una pequeña muestra de autenticación en ASP.NET Core usando Identity y JSON Web Tokens (JWT). Está pensado para enseñar de forma simple el flujo básico de registro, inicio de sesión y acceso a un endpoint protegido.

## ¿Qué incluye?

- Registro de usuarios con ASP.NET Core Identity
- Inicio de sesión y generación de un token JWT
- Endpoint público sin autenticación
- Endpoint protegido que requiere un token Bearer
- Persistencia de usuarios en SQLite

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core
- ASP.NET Core Identity
- JWT Bearer
- SQLite

## Requisitos

- https://sqlitebrowser.org/dl/ SQLite Browser para inspeccionar la base de datos
- https://www.jwt.io/ para validar el token JWT

## Estructura del proyecto

- `Controllers/AuthController.cs`: contiene los endpoints de registro e inicio de sesión
- `Controllers/TestController.cs`: expone un endpoint público y uno protegido
- `Infra/MyIdentityDbContext.cs`: contexto de Entity Framework para Identity
- `appsettings.json`: configuración de conexión a la base de datos y del JWT

## Endpoints disponibles

El proyecto expone estos endpoints:

- `POST /Auth/register`
- `POST /Auth/login`
- `GET /Test/public`
- `GET /Test/authorize`

## Ver la base de datos

La base de datos SQLite se genera automáticamente en la raíz del proyecto. Puedes abrirla con SQLite Browser para revisar los usuarios creados.

## Validar un JWT

Después de hacer login, copia el token recibido y pégalo en https://www.jwt.io/ para inspeccionarlo, comprobar su estructura y validar su contenido.

## Notas

Este proyecto es una muestra mínima y está pensado para aprender o probar el flujo básico de autenticación con Identity y JWT en ASP.NET Core.
