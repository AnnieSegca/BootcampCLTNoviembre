using Microsoft.EntityFrameworkCore;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Infraestructure.Persistence;

/// <summary>Lado de escritura: entidades con tracking para que EF detecte los cambios del agregado.</summary>
internal sealed class ProductRepository(ProductosDbContext db) : IProductRepository
{
    public Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        => db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);
    public Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        => db.Productos.AnyAsync(
            p => p.Name.ToLower() == name.ToLower() && (excludeId == null || p.Id != excludeId), ct);

    public async Task AddAsync(Product product, CancellationToken ct = default)
        => await db.Productos.AddAsync(product, ct);

    public void Add(Product product) => db.Productos.Add(product);
    public void Update(Product product)
        => db.Productos.Update(product);

    public void Remove(Product product)
        => db.Productos.Remove(product);
}
