using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Application.Abstractions.Data;
using Products.Cqrs.Domain.Productos;
using Products.Cqrs.Infraestructure.Persistence;
using Products.Cqrs.Infraestructure.ReadModels;


namespace Products.Cqrs.Infraestructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "BootcampDb";
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) 
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Falta la cadena de conexión 'ConnectionStrings:{ConnectionStringName}'. " +
                "Configurarla en appsettings.Development.json, user-secrets o la variable de entorno " +
                $"CConnectionsStrings__{ConnectionStringName}.");
        // Npgsql gestiona el Connection Pooking automáticamente (Pooling=true por defecto).
        // EnableRetryOnFailure reintenta ante fallas transitorias de red/servidor.
        services.AddDbContext<ProductosDbContext>(options => options.UseNpgsql(
            connectionString,
            npgsql => npgsql.EnableRetryOnFailure(maxRetryCount: 3)));

        // Escritura
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ProductosDbContext>());
        services.AddScoped<IProductRepository, ProductRepository>();

        // Lectura (podria usar otra conexion, ej. una replica de solo lectura)
        services.AddScoped<IProductosReadStore, ProductosReadStore>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }   
}