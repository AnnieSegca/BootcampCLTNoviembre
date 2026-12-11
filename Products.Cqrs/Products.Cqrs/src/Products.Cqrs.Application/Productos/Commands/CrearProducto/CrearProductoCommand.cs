

using Products.Cqrs.Application.Abstractions.Messaging;
using Products.Cqrs.Domain.Productos;

namespace Products.Cqrs.Application.Productos.Commands.CrearProducto;

public sealed record CrearProductoCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    EstadoProducto Estado = EstadoProducto.Activo) : ICommand<ProductoDetalleResponse>;
