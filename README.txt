Books API – .NET 8 + Clean Architecture + Docker + SQLite

API REST para gestionar libros, autores y usuarios, construida con .NET 8, siguiendo principios de Clean Architecture, autenticación JWT, migraciones con EF Core y soporte completo para despliegue en Docker (Linux, Mac y Windows).

🚀 Características principales

✔ .NET 8 Web API

✔ Arquitectura por capas: Domain, Application, Infrastructure, API

✔ Entity Framework Core + SQLite

✔ Autenticación JWT

✔ Validación de ISBN (SOAP/REST)

✔ Servicios externos y repositorios

✔ Dockerfile multi-stage (SDK + ASP.NET Runtime)

✔ Base de datos persistente vía volumen Docker

✔ Migraciones automáticas dentro del contenedor

🏗 Estructura del proyecto
BooksApi/
├── BooksApi/               → Capa API (Controllers, Program.cs)
├── Application/            → Servicios, DTOs, Interfaces
├── Domain/                 → Entidades (Book, Author, User)
├── Infrastructure/         → EF Core, Repositorios, Migrations
├── Dockerfile              → Imagen multi-stage
└── app.db                  → (Ignorado por git, solo local)

🐳 Docker: Build & Run
1️⃣ Construir la imagen

Ubicarse en la raíz donde está el Dockerfile:

docker build -t books-api .

2️⃣ Ejecutar el contenedor
docker run -d -p 8080:8080 --name booksapp books-api


La API quedará disponible en:

👉 http://localhost:8080/swagger

3️⃣ Persistencia de la base de datos (opcional, recomendado)

Para evitar que SQLite se borre al borrar el contenedor:

docker run -d -p 8080:8080 \
  -v booksdb:/app \
  --name booksapp \
  books-api

🔐 Credenciales por defecto

Un usuario administrador se crea automáticamente en la migración:

Campo	Valor
Username	admin
Password	123456

Hash BCrypt almacenado en DB:

$2a$11$TVpMkvlPuAk2lsP4y8xrk.BfnpFgXYWwA0xZNZLM/16X6S7W4wd7.

🧪 Endpoints principales (Swagger incluido)
🔑 Autenticación
Método	Endpoint	Descripción
POST	/auth/login	Login con JWT
📚 Libros
Método	Endpoint	Descripción
GET	/books	Listar libros
POST	/books	Crear libro
PUT	/books/{id}	Actualizar libro
DELETE	/books/{id}	Eliminar libro
✍ Autores
Método	Endpoint
GET	/authors
POST	/authors
PUT	/authors/{id}
DELETE	/authors/{id}
🗃 Migraciones (Local)

Crear migración:

Add-Migration InitialSqlite -Project Infrastructure -StartupProject BooksApi


Aplicar migración:

Update-Database -Project Infrastructure -StartupProject BooksApi

🐳 Migraciones dentro de Docker

No necesitas ejecutar nada: la API corre:

db.Database.Migrate();


Por lo que al iniciar el contenedor se crean las tablas automáticamente.

💾 Archivo Dockerfile (Multi-stage)
# ========================
# 1. Build stage (SDK)
# ========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BooksApi/BooksApi.csproj BooksApi/
COPY Application/Application.csproj Application/
COPY Domain/Domain.csproj Domain/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
RUN dotnet restore "BooksApi/BooksApi.csproj"

COPY . .
RUN dotnet publish "BooksApi/BooksApi.csproj" -c Release -o /app/publish

# ========================
# 2. Runtime stage
# ========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS="http://+:8080"

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BooksApi.dll"]

📦 Requisitos para levantar el proyecto local

.NET SDK 8.0

Visual Studio 2022 o VSCode

Docker Desktop actualizado

👨‍💻 Autor

Lizandro Torres
Desarrollador Backend / Full Stack