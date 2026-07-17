# MiAprendizaje API

> API REST desarrollada como proyecto de aprendizaje y portafolio técnico utilizando una arquitectura moderna basada en Clean Architecture, CQRS, JWT Authentication, Docker y SQL Server.

---

## Tecnologías

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT + Refresh Token
- CQRS (MediatR)
- FluentValidation
- AutoMapper
- Serilog
- Docker
- xUnit
- Moq



## Arquitectura

La solución implementa **Clean Architecture**, separando claramente la lógica de negocio de la infraestructura y de la capa de presentación.

![Arquitectura](docs/images/Arquitectura.png)

```text

src/

├── MiAprendizaje.API

├── MiAprendizaje.Application

├── MiAprendizaje.Domain

├── MiAprendizaje.Infrastructure

└── MiAprendizaje.Shared



tests/

├── MiAprendizaje.Application.Tests

└── MiAprendizaje.API.Tests

```



## Características implementadas



- Autenticación con JWT

- Refresh Tokens

- Registro e inicio de sesión

- Roles y políticas de autorización

- Administración básica de usuarios

- CRUD de Clientes

- CRUD de Productos

- Auditoría de operaciones

- Validación mediante FluentValidation

- Manejo global de excepciones

- Logging con Serilog

- Repository Pattern

- Unit of Work

- CQRS con MediatR

- Dockerización de API y SQL Server

- Pruebas unitarias



## Requisitos



## Docker

La solución puede ejecutarse completamente mediante Docker Compose.

![Docker](docs/images/docker.png)



- Docker Desktop

- Docker Compose



Para ejecutar sin Docker:



- .NET 10 SDK

- SQL Server



## Configuración



Copia el archivo de ejemplo:



```powershell

Copy-Item .env.example .env

```



Completa las variables del archivo `.env`.



Ejemplo:



```env

SA\_PASSWORD=TU\_PASSWORD\_LOCAL

ADMIN\_EMAIL=admin@miaprendizaje.com

ADMIN\_PASSWORD=TU\_PASSWORD\_LOCAL

JWT\_KEY=TU\_CLAVE\_JWT\_LARGA\_Y\_SEGURA

JWT\_ISSUER=MiAprendizaje.API

JWT\_AUDIENCE=MiAprendizaje.Client

JWT\_EXPIRATION\_MINUTES=30

JWT\_REFRESH\_TOKEN\_EXPIRATION\_DAYS=7

```



El archivo `.env` no debe publicarse en GitHub.



## Ejecución con Docker



Construir y levantar los servicios:



```powershell

docker compose up --build -d

```



Comprobar el estado:



```powershell

docker compose ps

```



Ver los logs de la API:



```powershell

docker compose logs --tail 100 api

```



## Swagger

La API expone documentación OpenAPI mediante Swagger.

![Swagger](docs/images/Swagger.png)



```text

http://localhost:18085/swagger

```



Detener los servicios:



```powershell

docker compose down

```



## Autenticación



### Registrar usuario



Ejecuta:



```text

POST /api/Auth/register

```



Ejemplo:



```json

{

&#x20; "nombreCompleto": "Usuario de Prueba",

&#x20; "email": "usuario@miaprendizaje.com",

&#x20; "password": "Password#Seguro2026"

}

```



### Iniciar sesión



Ejecuta:



```text

POST /api/Auth/login

```



Ejemplo:



```json

{

&#x20; "email": "usuario@miaprendizaje.com",

&#x20; "password": "Password#Seguro2026"

}

```



La respuesta incluye:



- Access Token

- Refresh Token

- Fecha de expiración

- Información del usuario

- Roles



### Autorizar en Swagger



1\. Ejecuta el endpoint de login.

2\. Copia el valor de `token`.

3\. Presiona el botón `Authorize`.

4\. Pega únicamente el token JWT.

5\. Ejecuta los endpoints protegidos.



## Endpoints principales



| Módulo | Ruta base |

|---|---|

| Autenticación | `/api/Auth` |

| Usuarios | `/api/Usuarios` |

| Clientes | `/api/Clientes` |

| Productos | `/api/Productos` |



## Pruebas



Ejecutar todas las pruebas:



```powershell

dotnet test

```



Ejecutar únicamente las pruebas unitarias:



```powershell

dotnet test tests/MiAprendizaje.Application.Tests/MiAprendizaje.Application.Tests.csproj

```



## Seguridad



Este repositorio no debe incluir:



- archivos `.env`;

- contraseñas reales;

- claves JWT reales;

- cadenas de conexión privadas;

- certificados;

- tokens;

- datos corporativos;

- nombres de servidores internos.



## Próximas mejoras



- Ampliar las pruebas de integración

- Implementar Testcontainers

- Agregar cobertura de código

- Publicar imagen en un registro Docker

- Desplegar la API en la nube



## Autor



Cristiam Sanchez



Proyecto personal de aprendizaje y portafolio técnico.

