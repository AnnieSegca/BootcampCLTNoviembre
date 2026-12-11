

using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos;

public sealed record ProductoResumenResponse(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    EstadoProducto Estado,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record ProductoDetalleResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    EstadoProducto Estado,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
