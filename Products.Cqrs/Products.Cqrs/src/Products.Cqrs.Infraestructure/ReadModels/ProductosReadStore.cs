using Microsoft.EntityFrameworkCore;
using Products.Cqrs.Application.Abstractions.Data;
using Products.Cqrs.Application.Productos;
using Products.Cqrs.Infraestructure.Persistence;

namespace Products.Cqrs.Infraestructure.ReadModels;

/// <summary>Lado de LECTURA: proyecciones directas a DTO, sin tracking y sin pasar por el agregado. EF genera un SELECT solo con las columnas necesarias. En produccion podr{ia apuntar a una replica de lectura de PostgreSQL o usar Dapper con SQL propio</summary>
internal sealed class ProductosReadStore(ProductosDbContext db) : IProductosReadStore
{
    public async Task<IReadOnlyList<ProductoResumenResponse>> ListarAsync(CancellationToken ct = default)
        => await db.Productos.AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new ProductoResumenResponse(
                p.Id,
                p.Name,
                p.Price,
                p.Stock,
                p.Estado,
                p.CreatedAt,
                p.UpdatedAt))
            .ToListAsync(ct);

    public Task<ProductoDetalleResponse?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => db.Productos.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductoDetalleResponse(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Stock,
                p.Estado,
                p.CreatedAt,
                p.UpdatedAt))
            .FirstOrDefaultAsync(ct);
}