# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copiar los .csproj y restaurar (mejora el cacheo de capas)
COPY PV_API/PV_API.csproj PV_API/
COPY PV_API.Data/PV_API.Data.csproj PV_API.Data/
COPY PV_API.DTOs/PV_API.DTOs.csproj PV_API.DTOs/
COPY PV_API.Model/PV_API.Model.csproj PV_API.Model/
RUN dotnet restore PV_API/PV_API.csproj

# copiar el resto del código y publicar
COPY . .
RUN dotnet publish PV_API/PV_API.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# render inyecta la variable PORT; la app escucha en ese puerto (8080 por defecto)
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet PV_API.dll"]