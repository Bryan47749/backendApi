using AppFacturacion.Infrastructure.Persistence;
using AppFacturacion.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AppFacturacion.IntegrationTests;

/// <summary>
/// WebApplicationFactory configurada para tests de integración:
/// - Reemplaza SQL Server por SQLite en memoria (misma conexión por factory)
/// - Reemplaza JWT por un auth handler que autentica todas las peticiones
/// - Crea el esquema de BD automáticamente antes del primer test
/// </summary>
public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _dbConnection = new("Data Source=:memory:");

    public async Task InitializeAsync()
    {
        await _dbConnection.OpenAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public new async Task DisposeAsync()
    {
        await _dbConnection.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureTestServices(services =>
        {
            // ── Reemplazar DbContext de SQL Server por SQLite en memoria ──
            // Remover todos los descriptores relacionados con AppDbContext
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (dbContextDescriptor is not null)
                services.Remove(dbContextDescriptor);

            var dbContextServiceDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(AppDbContext));
            if (dbContextServiceDescriptor is not null)
                services.Remove(dbContextServiceDescriptor);

            // Remover el proveedor SQL Server registrado internamente
            var sqlServerDescriptors = services
                .Where(d => d.ServiceType.FullName?.Contains("SqlServer") == true
                         || d.ServiceType.FullName?.Contains("IDbContextOptionsConfiguration") == true)
                .ToList();
            foreach (var descriptor in sqlServerDescriptors)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(_dbConnection));

            // ── Reemplazar autenticación JWT por el handler de prueba ──
            services.RemoveAll<IAuthenticationSchemeProvider>();

            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName, _ => { });

            // Actualizar la política de fallback para que use el esquema de prueba
            services.AddAuthorizationBuilder()
                .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder(
                    TestAuthHandler.SchemeName)
                    .RequireAuthenticatedUser()
                    .Build());
        });
    }
}
