# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor de depuración y cómo Visual Studio usa este Dockerfile para compilar sus imágenes para una depuración más rápida.

# Esta fase se usa cuando se ejecuta desde VS en modo rápido (valor predeterminado para la configuración de depuración)
# -------------------------------------------------------------
# ETAPA 1: RUNTIME (Imagen base ligera para la ejecución final)
# -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase se usa para compilar el proyecto de servicio
# -------------------------------------------------------------
# ETAPA 2: BUILD (Imagen pesada con el SDK para compilar)
# -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiamos solo el archivo del proyecto para restaurar dependencias (Optimiza la caché)
COPY ["MiIA.WebApi/MiIA.WebApi.csproj", "MiIA.WebApi/"]
RUN dotnet restore "./MiIA.WebApi/MiIA.WebApi.csproj"

# Copiamos el resto de los archivos fuentes y compilamos
COPY . .
WORKDIR "/src/MiIA.WebApi"
RUN dotnet build "./MiIA.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase se usa para publicar el proyecto de servicio que se copiará en la fase final.
# -------------------------------------------------------------
# ETAPA 3: PUBLISH (Prepara los archivos optimizados listos para producción)
# -------------------------------------------------------------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MiIA.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase se usa en producción o cuando se ejecuta desde VS en modo normal (valor predeterminado cuando no se usa la configuración de depuración)
# -------------------------------------------------------------
# ETAPA 4: FINAL (Une el Runtime de la Etapa 1 con los binarios de la Etapa 3)
# -------------------------------------------------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MiIA.WebApi.dll"]