# ========================
# 1. Build stage (SDK)
# ========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj
COPY BooksApi/BooksApi.csproj BooksApi/
COPY Application/Application.csproj Application/
COPY Domain/Domain.csproj Domain/
COPY Infrastructure/Infrastructure.csproj Infrastructure/

# Restaurar paquetes
RUN dotnet restore "BooksApi/BooksApi.csproj"

# Copiar código completo
COPY . .

# Publicar aplicación
RUN dotnet publish "BooksApi/BooksApi.csproj" -c Release -o /app/publish

# ========================
# 2. Runtime stage (ASP.NET)
# ========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Puerto interno expuesto
EXPOSE 8080

# API disponible desde cualquier interfaz
ENV ASPNETCORE_URLS=http://+:8080

# Copiar artefactos publicados
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BooksApi.dll"]
