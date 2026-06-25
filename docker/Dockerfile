# Multi-stage Dockerfile for AppFacturacion API (.NET 10)

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy source and restore dependencies
COPY src ./src
RUN dotnet restore ./src/AppFacturacion.Api/AppFacturacion.Api.csproj

# Publish application
RUN dotnet publish ./src/AppFacturacion.Api/AppFacturacion.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AppFacturacion.Api.dll"]
