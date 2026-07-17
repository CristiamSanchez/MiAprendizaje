# =========================
# Etapa 1: compilación
# =========================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiamos primero los archivos de proyecto para aprovechar la caché.


COPY ["src/MiAprendizaje.API/MiAprendizaje.API.csproj", "src/MiAprendizaje.API/"]
COPY ["src/MiAprendizaje.Application/MiAprendizaje.Application.csproj", "src/MiAprendizaje.Application/"]
COPY ["src/MiAprendizaje.Domain/MiAprendizaje.Domain.csproj", "src/MiAprendizaje.Domain/"]
COPY ["src/MiAprendizaje.Infrastructure/MiAprendizaje.Infrastructure.csproj", "src/MiAprendizaje.Infrastructure/"]
COPY ["src/MiAprendizaje.Shared/MiAprendizaje.Shared.csproj", "src/MiAprendizaje.Shared/"]

RUN dotnet restore "src/MiAprendizaje.API/MiAprendizaje.API.csproj"

# Copiamos el resto del código.
COPY . .

RUN dotnet publish \
    "src/MiAprendizaje.API/MiAprendizaje.API.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

# =========================
# Etapa 2: ejecución
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 8080

ENTRYPOINT ["dotnet", "MiAprendizaje.API.dll"]