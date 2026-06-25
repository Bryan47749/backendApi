# Database First (EF Core)

Este proyecto esta preparado para un flujo Database First con SQL Server.

## Scaffold inicial

Ejecuta desde la raiz de la solucion:

```powershell
dotnet ef dbcontext scaffold "Server=.;Database=AppFacturacion;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --project src/AppFacturacion.Infrastructure --startup-project src/AppFacturacion.Api --context AppDbContext --context-dir Persistence --output-dir Persistence/Generated --data-annotations --use-database-names --no-onconfiguring
```

## Recomendaciones

- Mantener entidades scaffolded en `Persistence/Generated` y extender con clases parciales.
- Configuraciones adicionales por Fluent API en clases `IEntityTypeConfiguration<T>` fuera de la carpeta generada.
- Controlar cambios de esquema con un proceso formal de migraciones y versionado de base de datos.
