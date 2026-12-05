

namespace Products.Cqrs.Application.Productos;

public sealed record ProductoResumenResponse(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    string Estado);

public sealed record ProductoDetalleResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string Estado);
