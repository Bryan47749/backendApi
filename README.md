# AppFacturacion Backend

Guia rapida para compilar, crear imagen Docker y levantar la API.

## Requisitos

- .NET SDK 10
- Docker Desktop

## Ejecutar en local (sin Docker)

1. Restaurar paquetes:

```bash
dotnet restore AppFacturacion.Backend.slnx
```

2. Compilar:

```bash
dotnet build AppFacturacion.Backend.slnx
```

3. Ejecutar API:

```bash
dotnet run --project src/AppFacturacion.Api/AppFacturacion.Api.csproj
```

## Crear imagen Docker

Desde la raiz del repositorio:

```bash
docker build -f docker/Dockerfile -t app-facturacion-api .
```

## Levantar API + SQL Server con Docker Compose

Desde la raiz del repositorio:

```bash
docker compose -f docker/docker-compose.yml up --build -d
```

Ver estado de contenedores:

```bash
docker compose -f docker/docker-compose.yml ps
```

Detener servicios:

```bash
docker compose -f docker/docker-compose.yml down
```

Detener y borrar volumen de SQL Server:

```bash
docker compose -f docker/docker-compose.yml down -v
```

## URLs utiles

- Swagger (modo Development): http://localhost:8080/swagger
- Health Live: http://localhost:8080/health/live
- Health Ready: http://localhost:8080/health/ready

## Donde cambiar configuracion importante

### Cadena de conexion (local)

Archivo:

- src/AppFacturacion.Api/appsettings.json

Clave:

- `ConnectionStrings:DefaultConnection`

### Cadena de conexion (Docker)

Archivo:

- docker/docker-compose.yml

Variable de entorno:

- `ConnectionStrings__DefaultConnection`

Nota: en Docker debe usar `Server=sqlserver` (nombre del servicio), no `localhost`.

### Password de SQL Server en Docker

Archivo:

- docker/docker-compose.yml

Variables:

- `MSSQL_SA_PASSWORD`
- password dentro de `ConnectionStrings__DefaultConnection`

Ambas deben coincidir.

### JWT

Archivo:

- src/AppFacturacion.Api/appsettings.json

Seccion:

- `Jwt` (`Issuer`, `Audience`, `SecretKey`, `AccessTokenMinutes`)

### CORS

Archivo:

- src/AppFacturacion.Api/appsettings.json

Seccion:

- `Cors:AllowedOrigins`

## Flujo recomendado para desarrollo

1. Ajustar cadena de conexion y valores JWT/CORS.
2. Ejecutar con `dotnet run` para desarrollo local rapido.
3. Validar endpoints en Swagger.
4. Si necesitas entorno completo, levantar con Docker Compose.
