using Microsoft.EntityFrameworkCore;
using Products.Cqrs.Application.Abstractions;
using Products.Cqrs.Domain.Productos;
using Npgsql;
using Products.Cqrs.Domain;

namespace Products.Cqrs.Infraestructure.Persistence;

/// <summary>
/// 1. El Nucleo (DbContext) + 2. Colecciones (DbSet). Tambien es la Unidad de Trabajo:
/// SaveChangesAsync confirma todos los cambios del comando en una sola transaccion.
/// </summary>
public sealed class ProductosDbContext(DbContextOptions<ProductosDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Productos => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductosDbContext).Assembly);
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "ux_products_name_lower"
        })
        {
            // Carrera entre dos requests concurrentes que pasaron la validacioini previa: el indice unico
            //throw new CannotUnloadAppDomainException("Ya existe un producto con ese nombre.");
            throw new DomainException("Ya existe un producto con ese nombre.");
        }
    }
}